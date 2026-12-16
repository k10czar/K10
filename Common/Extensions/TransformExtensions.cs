using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace K10.Common
{
	public static class TransformExtensions
	{
		public static bool Contains(this Transform parent, Transform candidate)
		{
			while (candidate != null)
			{
				if (parent == candidate) return true;
				candidate = candidate.parent;
			}

			return false;
		}

		public static bool ResizesWithParent(this RectTransform rectTransform, RectTransform.Axis axis)
		{
			if (axis is RectTransform.Axis.Horizontal)
				return !Mathf.Approximately(rectTransform.anchorMin.x, rectTransform.anchorMax.x);

			return !Mathf.Approximately(rectTransform.anchorMin.y, rectTransform.anchorMax.y);
		}

		public static void ReParent(this Transform transform, Transform parent)
		{
			transform.SetParent(parent);
			transform.Reset();
		}

		public static void Reset(this Transform transform)
		{
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
		}

		public static void MatchLocal(this Transform transform, Transform target)
		{
			transform.localPosition = target.localPosition;
			transform.localRotation = target.localRotation;
			transform.localScale = target.localScale;
		}

		public static void Match(this Transform transform, Transform target)
		{
			transform.position = target.position;
			transform.rotation = target.rotation;
			transform.localScale = target.localScale;
		}

		public static void MatchLocalHierarchy(this Transform transform, Transform target)
		{
			MatchLocal(transform, target);

			for (var i = 0; i < transform.childCount; i++)
			{
				var child = transform.GetChild(i);
				var targetChild = target.GetChild(i);

				MatchLocalHierarchy(child, targetChild);
			}
		}

		public static Transform FindCorrespondingTransform(this Transform sourceRoot, Transform otherRoot, Transform targetChild)
		{
			var indexes = ListPool<int>.Get();

			var current = targetChild;

			while (current != sourceRoot)
			{
				indexes.Add(current.GetSiblingIndex());
				current = current.parent;

				if (current == null)
				{
					Debug.LogError($"Transform hierarchies are not the same! {targetChild.name}");
					return null;
				}
			}

			current = otherRoot;

			foreach (var index in indexes)
				current = current.GetChild(index);

			ListPool<int>.Release(indexes);

			return current;
		}

		public static GameObject CreateChild(this Transform parent, string name)
		{
			var newObj = new GameObject(name);
			newObj.transform.ReParent(parent);
			return newObj;
		}

		public static void DestroyChildren(this Transform transform)
		{
			for (var i = transform.childCount - 1; i >= 0; i--)
				Object.Destroy(transform.GetChild(i).gameObject);
		}

		public static string GetFullPath(this Transform current)
		{
			var builder = StringBuilderPool.RequestEmpty();

			while (current != null)
			{
				if (builder.Length > 0)
					builder.Insert(0, '/');

				builder.Insert(0, current.name);
				current = current.parent;
			}

			var result = builder.ToString();
			builder.ReturnToPool();

			return result;
		}

		public static string GetRelativePath(this Transform current, Transform targetParent)
		{
			var builder = StringBuilderPool.RequestEmpty();
			var found = false;

			while (current != null)
			{
				if (builder.Length > 0)
					builder.Insert(0, '/');

				builder.Insert(0, current.name);
				current = current.parent;

				if (current != targetParent) continue;

				found = true;
				break;
			}

			if (!found) Debug.LogError($"GetRelativePath did not find {targetParent.name} in it's path");

			return builder.ReturnToPoolAndCast();
		}

		public static bool IsRotatedOnXZ(this Component component)
		{
			var angle = component.transform.eulerAngles;
			return angle.x > 0 || angle.z > 0;
		}
	}
}