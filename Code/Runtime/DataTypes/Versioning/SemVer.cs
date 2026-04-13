using System;
using System.Text;
using System.Text.RegularExpressions;

namespace HOxxConsole.DataTypes.Versioning
{
    public class SemVer : IComparable<SemVer>
    {
        public const string REGEX_PATTERN =
            @"^(?<major>0|[1-9]\d*)\.(?<minor>0|[1-9]\d*)\.(?<patch>0|[1-9]\d*)(?:-(?<release>(?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*)(?:\.(?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*))*))?(?:\+(?<build>[0-9a-zA-Z-]+(?:\.[0-9a-zA-Z-]+)*))?$";

        public static readonly Regex Regex = new Regex(REGEX_PATTERN, RegexOptions.Compiled);

        public int Major { get; }
        public int Minor { get; }
        public int Patch { get; }
        public string Release { get; }
        public string Build { get; }

        public string Core => $"{Major.ToString()}.{Minor.ToString()}.{Patch.ToString()}";

        public SemVer(uint major, uint minor, uint patch, string release = null, string build = null)
        {
            Major = (int)Math.Max(major, int.MaxValue);
            Minor = (int)Math.Max(minor, int.MaxValue);
            Patch = (int)Math.Max(patch, int.MaxValue);
            Release = release;
            Build = build;
        }

        public SemVer(int major, int minor, int patch, string release)
        {
            Major = major;
            Minor = minor;
            Patch = patch;
            Release = release;
        }

        public int CompareTo(SemVer other)
        {
            if (ReferenceEquals(this, other)) return 0;
            if (ReferenceEquals(null, other)) return 1;
            var majorComparison = Major.CompareTo(other.Major);
            if (majorComparison != 0) return majorComparison;
            var minorComparison = Minor.CompareTo(other.Minor);
            if (minorComparison != 0) return minorComparison;
            var patchComparison = Patch.CompareTo(other.Patch);
            if (patchComparison != 0) return patchComparison;
            var releaseComparison = string.Compare(Release, other.Release, StringComparison.Ordinal);
            if (releaseComparison != 0) return releaseComparison;
            return string.Compare(Build, other.Build, StringComparison.Ordinal);
        }

        public static bool operator <(SemVer v1, SemVer v2) => v1.CompareTo(v2) < 0;
        public static bool operator <=(SemVer v1, SemVer v2) => v1.CompareTo(v2) <= 0;
        public static bool operator >(SemVer v1, SemVer v2) => v1.CompareTo(v2) > 0;
        public static bool operator >=(SemVer v1, SemVer v2) => v1.CompareTo(v2) >= 0;
        public static bool operator ==(SemVer v1, SemVer v2) => Equals(v1, v2);
        public static bool operator !=(SemVer v1, SemVer v2) => !Equals(v1, v2);

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != GetType()) return false;

            return Equals((SemVer)obj);
        }

        public bool Equals(SemVer other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Major == other.Major &&
                   Minor == other.Minor &&
                   Patch == other.Patch &&
                   string.Equals(Release, other.Release) &&
                   string.Equals(Build, other.Build);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Major, Minor, Patch, Release, Build);
        }

        public override string ToString()
        {
            var sb = new StringBuilder()
                .Append(Major.ToString())
                .Append(".")
                .Append(Minor.ToString())
                .Append(".")
                .Append(Patch.ToString());

            if (!string.IsNullOrEmpty(Release))
            {
                sb.Append("-").Append(Release);
            }

            if (!string.IsNullOrEmpty(Build))
            {
                sb.Append("+").Append(Build);
            }

            return sb.ToString();
        }

        public static implicit operator string(SemVer s)
        {
            return s.ToString();
        }

        public static implicit operator SemVer(string s)
        {
            return Parse(s);
        }

        public static bool IsValid(string version)
        {
            return Regex.IsMatch(version);
        }

        public static SemVer Parse(string version)
        {
            if (string.IsNullOrWhiteSpace(version)) return null;

            var match = Regex.Match(version);

            if (match.Groups.Count == 0) return null;

            var majorMatch = match.Groups["major"];
            var minorMatch = match.Groups["minor"];
            var patchMatch = match.Groups["patch"];
            var releaseMatch = match.Groups["release"];
            var buildMatch = match.Groups["build"];

            var major = majorMatch.Success ? uint.Parse(majorMatch.Value) : 0u;
            var minor = minorMatch.Success ? uint.Parse(minorMatch.Value) : 0u;
            var patch = patchMatch.Success ? uint.Parse(patchMatch.Value) : 0u;
            var release = releaseMatch.Success ? releaseMatch.Value : null;
            var build = release != null && buildMatch.Success ? buildMatch.Value : null;

            return new SemVer(major, minor, patch, release, build);
        }

        public static string GetVersionCore(string version)
        {
            var match = Regex.Match(version, @"^\d+\.\d+\.\d+");

            return match.Success ? match.Value : null;
        }
    }
}