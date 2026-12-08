using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MoAnToan
{
    /// <summary>
    /// Ảnh pixel art sinh bằng ComfyUI (LoRA pixel) đặt trong Resources/Art.
    /// Thiếu ảnh nào thì trả về null để màn hình dùng lại hình vẽ bằng code (VG).
    /// </summary>
    public static class Art
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string name)
        {
            Sprite s;
            if (cache.TryGetValue(name, out s)) return s;
            s = Resources.Load<Sprite>("Art/" + name);
            if (s == null)
            {
                var t = Resources.Load<Texture2D>("Art/" + name);
                if (t != null)
                {
                    s = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100);
                }
            }
            cache[name] = s;
            return s;
        }

        public static bool Has(string name) { return Get(name) != null; }

        /// <summary>
        /// Khung cao h, ảnh phủ kín (cắt phần thừa, giữ tỉ lệ), bo góc nhẹ.
        /// Trả về null nếu chưa có ảnh.
        /// </summary>
        public static RectTransform Cover(Transform parent, string name, float h, Color? tint = null, float focus = 0.5f)
        {
            var sp = Get(name);
            if (sp == null) return null;
            var frame = UIK.RT("Art_" + name, parent);
            UIK.LE(frame.gameObject, h, h);
            frame.gameObject.AddComponent<RectMask2D>();
            var holder = UIK.RT("Pic", frame);
            holder.anchorMin = holder.anchorMax = new Vector2(0.5f, 0.5f);
            // focus: 0 = giữ phần trên ảnh, 0.5 = giữa, 1 = phần dưới (ảnh dọc bị cắt khi khung thấp)
            holder.pivot = new Vector2(0.5f, 1f - Mathf.Clamp01(focus));
            var img = holder.gameObject.AddComponent<Image>();
            img.sprite = sp;
            img.color = tint ?? Color.white;
            img.raycastTarget = false;
            var fit = holder.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = sp.rect.width / sp.rect.height;
            return frame;
        }

        /// <summary>Khung ảnh rộng w, cao theo tỉ lệ ảnh (ảnh dọc 9:16 trong thẻ). Trả về null nếu chưa có ảnh.</summary>
        public static RectTransform Portrait(Transform parent, string name, float w)
        {
            var sp = Get(name);
            if (sp == null) return null;
            float h = w * sp.rect.height / sp.rect.width;
            var frame = Cover(parent, name, h);
            var le = frame.GetComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = w; le.flexibleWidth = 0;
            return frame;
        }

        /// <summary>Ảnh nền phủ kín khung cha, nằm dưới mọi thứ khác. focus như Cover.</summary>
        public static RectTransform Backdrop(Transform parent, string name, float focus = 0f)
        {
            var sp = Get(name);
            if (sp == null) return null;
            var frame = UIK.RT("Backdrop_" + name, parent);
            UIK.Stretch(frame);
            frame.SetAsFirstSibling();
            frame.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            frame.gameObject.AddComponent<RectMask2D>();
            var holder = UIK.RT("Pic", frame);
            holder.anchorMin = holder.anchorMax = new Vector2(0.5f, 0.5f);
            holder.pivot = new Vector2(0.5f, 1f - Mathf.Clamp01(focus));
            var img = holder.gameObject.AddComponent<Image>();
            img.sprite = sp; img.raycastTarget = false;
            var fit = holder.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = sp.rect.width / sp.rect.height;
            return frame;
        }

        /// <summary>Ảnh giữ nguyên tỉ lệ (logo...), cao h, căn giữa. Trả về null nếu chưa có ảnh.</summary>
        public static Image Fit(Transform parent, string name, float h)
        {
            var sp = Get(name);
            if (sp == null) return null;
            var row = UIK.RT("Logo_" + name, parent);
            UIK.LE(row.gameObject, h, h);
            // ảnh neo sát mép trái, rộng theo đúng tỉ lệ ảnh
            var rt = UIK.RT("Pic", row);
            rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(h * sp.rect.width / sp.rect.height, 0);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sp; img.preserveAspect = true; img.raycastTarget = false;
            return img;
        }

        /// <summary>Ảnh icon vuông, giữ tỉ lệ, đặt giữa ô cha. Trả về null nếu chưa có ảnh.</summary>
        public static Image Icon(Transform parent, string name, float size)
        {
            var sp = Get(name);
            if (sp == null) return null;
            var rt = UIK.RT("Icon_" + name, parent);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(size, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }
    }
}
