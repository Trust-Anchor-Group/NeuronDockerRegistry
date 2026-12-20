using TAG.Networking.DockerRegistry.Model;

namespace TAG.Networking.DockerRegistry
{
    public class ReferencedManifest
    {
        public IManifest? Manifest;
        public long Size;
        public string RepositoryName = string.Empty;
        public string Tag = string.Empty;
        public HashDigest Digest = new HashDigest();
    }
}
