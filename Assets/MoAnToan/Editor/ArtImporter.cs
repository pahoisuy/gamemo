using UnityEditor;
using UnityEngine;

namespace MoAnToan.EditorTools
{
    /// <summary>Ảnh trong Assets/MoAnToan/Resources/Art tự nhập dạng Sprite, lọc Bilinear có mipmap (ảnh thu nhỏ nhiều vẫn mịn).</summary>
    public class ArtImporter : AssetPostprocessor
    {
        public override uint GetVersion() { return 3; }

        void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').Contains("/MoAnToan/Resources/Art/")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = FilterMode.Bilinear;
            ti.mipmapEnabled = true;
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
