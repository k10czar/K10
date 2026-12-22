using System.Collections.Generic;
using System.IO;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Unity.CompilationPipeline.Common.Diagnostics;
using Unity.CompilationPipeline.Common.ILPostProcessing;

namespace K10.CodeGen
{
    /// <summary>
    /// UnityEngine.HideInCallstack is sealed and Unity looks it up by exact type,
    /// so [AggressiveHideCallstack] methods get the real attribute added at compile time.
    /// </summary>
    internal class AggressiveHideCallstackILPostProcessor : ILPostProcessor
    {
        private const string DefineSymbol = "DEBUG_HIDE_CALLSTACK";
        private const string MarkerAssemblyName = "K10";
        private const string MarkerAttributeFullName = "Rogue.Helpers.AggressiveHideCallstackAttribute";
        private const string CoreModuleName = "UnityEngine.CoreModule";
        private const string HideInCallstackFullName = "UnityEngine.HideInCallstackAttribute";

        public override ILPostProcessor GetInstance() => this;

        public override bool WillProcess(ICompiledAssembly compiledAssembly)
        {
            if (!compiledAssembly.Defines.Contains(DefineSymbol)) return false;

            return compiledAssembly.Name == MarkerAssemblyName
                || compiledAssembly.References.Any(path => Path.GetFileNameWithoutExtension(path) == MarkerAssemblyName);
        }

        public override ILPostProcessResult Process(ICompiledAssembly compiledAssembly)
        {
            using var resolver = new ReferencesAssemblyResolver(compiledAssembly.References);
            using var assembly = ReadAssembly(compiledAssembly, resolver);
            var module = assembly.MainModule;

            if (compiledAssembly.Name == MarkerAssemblyName && module.GetType(MarkerAttributeFullName) == null)
                return new ILPostProcessResult(null, new List<DiagnosticMessage> { MissingMarkerWarning() });

            var targets = module.GetTypes()
                .SelectMany(type => type.Methods)
                .Where(method => HasAttribute(method, MarkerAttributeFullName) && !HasAttribute(method, HideInCallstackFullName))
                .ToList();

            if (targets.Count == 0) return new ILPostProcessResult(null);

            var coreModule = resolver.Resolve(new AssemblyNameReference(CoreModuleName, null));

            var hideInCallstackCtor = coreModule.MainModule.GetType(HideInCallstackFullName).Methods
                .First(method => method.IsConstructor && !method.IsStatic && !method.HasParameters);
            var hideInCallstackCtorRef = module.ImportReference(hideInCallstackCtor);

            foreach (var method in targets)
                method.CustomAttributes.Add(new CustomAttribute(hideInCallstackCtorRef));

            return new ILPostProcessResult(WriteAssembly(assembly));
        }

        private static DiagnosticMessage MissingMarkerWarning() => new()
        {
            DiagnosticType = DiagnosticType.Warning,
            MessageData = $"{nameof(AggressiveHideCallstackILPostProcessor)}: {MarkerAttributeFullName} not found in {MarkerAssemblyName}. Update {nameof(MarkerAttributeFullName)} after moving or renaming the attribute."
        };

        private static bool HasAttribute(MethodDefinition method, string attributeFullName)
            => method.HasCustomAttributes && method.CustomAttributes.Any(attribute => attribute.AttributeType.FullName == attributeFullName);

        private static AssemblyDefinition ReadAssembly(ICompiledAssembly compiledAssembly, IAssemblyResolver resolver)
        {
            var pdb = compiledAssembly.InMemoryAssembly.PdbData;
            var hasSymbols = pdb is { Length: > 0 };

            var readerParameters = new ReaderParameters
            {
                AssemblyResolver = resolver,
                ReadingMode = ReadingMode.Immediate,
                ReadSymbols = hasSymbols,
                SymbolReaderProvider = hasSymbols ? new PortablePdbReaderProvider() : null,
                SymbolStream = hasSymbols ? new MemoryStream(pdb) : null
            };

            return AssemblyDefinition.ReadAssembly(new MemoryStream(compiledAssembly.InMemoryAssembly.PeData), readerParameters);
        }

        private static InMemoryAssembly WriteAssembly(AssemblyDefinition assembly)
        {
            var pe = new MemoryStream();
            var pdb = new MemoryStream();

            var writerParameters = new WriterParameters
            {
                SymbolWriterProvider = new PortablePdbWriterProvider(),
                WriteSymbols = true,
                SymbolStream = pdb
            };

            assembly.Write(pe, writerParameters);
            return new InMemoryAssembly(pe.ToArray(), pdb.ToArray());
        }

        private sealed class ReferencesAssemblyResolver : IAssemblyResolver
        {
            private readonly string[] _referencePaths;
            private readonly Dictionary<string, AssemblyDefinition> _cache = new();

            public ReferencesAssemblyResolver(string[] referencePaths)
            {
                _referencePaths = referencePaths;
            }

            public AssemblyDefinition Resolve(AssemblyNameReference name)
                => Resolve(name, new ReaderParameters(ReadingMode.Deferred));

            public AssemblyDefinition Resolve(AssemblyNameReference name, ReaderParameters parameters)
            {
                lock (_cache)
                {
                    if (_cache.TryGetValue(name.Name, out var cached))
                        return cached;

                    var path = _referencePaths.FirstOrDefault(reference => Path.GetFileNameWithoutExtension(reference) == name.Name);
                    if (path == null) return null;

                    parameters.AssemblyResolver = this;
                    var definition = AssemblyDefinition.ReadAssembly(path, parameters);
                    _cache[name.Name] = definition;
                    return definition;
                }
            }

            public void Dispose()
            {
                lock (_cache)
                {
                    foreach (var definition in _cache.Values)
                        definition.Dispose();

                    _cache.Clear();
                }
            }
        }
    }
}
