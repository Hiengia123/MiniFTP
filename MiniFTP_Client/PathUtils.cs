using System;

namespace MiniFTP_Client
{
    internal static class PathUtils
    {
        public static string GetParentRel(string rel)
        {
            if (string.IsNullOrEmpty(rel) || rel == "/") return "/";
            string t = rel.TrimEnd('/');
            int idx = t.LastIndexOf('/');
            if (idx <= 0) return "/";
            return t.Substring(0, idx);
        }

        public static string NodeTagToRelPath(string tag)
        {
            if (string.IsNullOrEmpty(tag)) return "/";
            if (!tag.StartsWith("/")) return "/" + tag.TrimStart('/');
            return tag;
        }

        public static string CombineRel(string baseRel, string name)
        {
            if (baseRel == "/" || string.IsNullOrEmpty(baseRel)) return "/" + name;
            return baseRel.TrimEnd('/') + "/" + name;
        }
    }
}
