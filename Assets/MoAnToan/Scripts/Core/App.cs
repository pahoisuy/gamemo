using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MoAnToan
{
    /// <summary>
    /// Điểm vào: tự tạo camera, EventSystem, Canvas khi bấm Play ở bất kỳ scene nào của project này,
    /// rồi hiện menu chọn 2 game.
    /// </summary>
    public class App : MonoBehaviour
    {
        public static App I;
        public static float ColumnWidth = 420;

        public RectTransform Column;
        CanvasScaler scaler;
        RectTransform canvasRT;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I == null && FindFirstObjectByType<App>() == null) new GameObject("MoAnToanApp").AddComponent<App>();
        }

        void Awake()
        {
            if (I != null && I != this) { Destroy(gameObject); return; }
            I = this;
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            UIK.Init();
            Sfx.Init(gameObject);
            Sfx.Muted = PlayerPrefs.GetInt("mat_mute", 0) == 1;

            var cam = Camera.main;
            if (cam == null)
            {
                var cg = new GameObject("Main Camera");
                cg.tag = "MainCamera";
                cam = cg.AddComponent<Camera>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = UIK.Bg;
            cam.orthographic = true;
            if (FindFirstObjectByType<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                var t = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
                if (t != null) es.AddComponent(t); else es.AddComponent<StandaloneInputModule>();
            }

            var cgo = new GameObject("Canvas", typeof(RectTransform));
            var canvas = cgo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.pixelPerfect = false;
            scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(420, 860);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            cgo.AddComponent<GraphicRaycaster>();
            canvasRT = (RectTransform)cgo.transform;

            var bg = UIK.Flat(cgo.transform, UIK.Bg, "Background");
            UIK.Stretch(bg.rectTransform);
            bg.raycastTarget = false;

            Column = UIK.RT("Column", cgo.transform);
            Column.anchorMin = new Vector2(0.5f, 0); Column.anchorMax = new Vector2(0.5f, 1);
            Column.pivot = new Vector2(0.5f, 0.5f);
            Column.sizeDelta = new Vector2(420, 0);

            UIK.OverlayRoot = UIK.RT("Overlay", cgo.transform);
            UIK.Stretch(UIK.OverlayRoot);

            Layout();
            ShowMenu();
        }

        void Update() { Layout(); }

        void Layout()
        {
            if (scaler == null) return;
            scaler.matchWidthOrHeight = Screen.width > Screen.height * 0.62f ? 1f : 0f;
            float w = canvasRT.rect.width;
            if (w <= 0) return;
            ColumnWidth = Mathf.Min(w, 560);
            Column.sizeDelta = new Vector2(ColumnWidth, 0);
        }

        /// <summary>Xóa màn hình hiện tại (cột chính và overlay).</summary>
        public RectTransform NewScreen()
        {
            UIK.Clear(Column);
            UIK.Clear(UIK.OverlayRoot);
            return Column;
        }

        public void ShowMenu()
        {
            var root = NewScreen();
            ScrollRect sr;
            var c = UIK.Scroll(root, 14, 18, out sr);
            UIK.Stretch((RectTransform)sr.transform);

            bool bg = Art.Backdrop(root, "menu_bg", 0f) != null;
            // nền dọc: chừa phần trên để thấy tranh khu mỏ, thẻ nằm đè lên phần cỏ phía dưới
            UIK.Spacer(c, bg ? Mathf.Max(120f, canvasRT.rect.height * 0.30f) : 10);
            var intro = UIK.Card(c, UIK.P, 18, 4);
            UIK.Txt(intro.transform, "AN TOÀN HẦM LÒ", 15, UIK.Y, FontStyle.Bold);
            UIK.Txt(intro.transform, "Bản test 2 game", 30, UIK.Ink, FontStyle.Bold);
            UIK.Txt(intro.transform, "Ý tưởng 5 và 6 — học và nhận diện quy định an toàn lao động trong khai thác than hầm lò.", 16, UIK.Mute);

            GameCard(c, "5", "Chinh phục đường lò", "Thử thách mỗi ngày: trạm học 60–90 giây, tim, chuỗi ngày, ôn câu sai, xếp hạng tổ.", "book", "card5", "ic_helmet", () => new Game5().Start());
            GameCard(c, "6", "Đường lò không sai sót", "Quan sát từng đoạn lò: an toàn thì đi tiếp, thấy bất thường thì báo cáo và chỉ ra chỗ sai.", "helmet", "card6", "ic_search", () => new Game6().Start());

            var foot = UIK.Card(c, UIK.P, 14, 8);
            Button mute = null;
            mute = UIK.Btn(foot.transform, Sfx.Muted ? "Âm thanh: Tắt" : "Âm thanh: Bật", UIK.P, UIK.Ink, 16, () =>
            {
                Sfx.Muted = !Sfx.Muted;
                PlayerPrefs.SetInt("mat_mute", Sfx.Muted ? 1 : 0);
                UIK.Label(mute).text = Sfx.Muted ? "Âm thanh: Tắt" : "Âm thanh: Bật";
            }, 52);
            UIK.Txt(foot.transform, "Nội dung câu hỏi và quy định là bản mẫu để test, cần cán bộ an toàn rà soát theo QCVN 01:2011/BCT và nội quy của đơn vị.", 13, UIK.Mute);
            UIK.Spacer(c, 20);
        }

        static void GameCard(Transform p, string num, string title, string desc, string icon, string art, string badgePic, Action open)
        {
            var card = UIK.Card(p, UIK.P, 14, 10);
            var row = UIK.RT("Row", card.transform);
            var hl = UIK.HL(row.gameObject, 14, 0, false);
            hl.childForceExpandHeight = false;
            hl.childAlignment = TextAnchor.MiddleLeft;

            // ảnh dọc 9:16 bên trái; chưa có ảnh thì dùng huy hiệu tròn như cũ
            if (Art.Portrait(row, art, 116) == null)
            {
                var badge = UIK.Box(row, UIK.Y, UIK.Circle, "Badge");
                UIK.LE(badge.gameObject, 52, 52, -1, 52, 52);
                if (Art.Icon(badge.transform, badgePic, 44) == null)
                {
                    var ic = VG.Icon(badge.transform, icon, UIK.Dark, 30);
                    ic.rectTransform.anchoredPosition = Vector2.zero;
                }
            }

            var col = UIK.RT("Info", row);
            UIK.VL(col.gameObject, 8);
            UIK.LE(col.gameObject, -1, -1, 1);
            UIK.Txt(col, "Ý tưởng " + num, 13, UIK.Y, FontStyle.Bold);
            if (Art.Fit(col, "logo" + num, 58) == null) UIK.Txt(col, title, 20, UIK.Ink, FontStyle.Bold);
            UIK.Txt(col, desc, 14, UIK.Mute);
            UIK.Btn(col, "Chơi", UIK.Y, UIK.Dark, 18, open, 50);
        }
    }
}
