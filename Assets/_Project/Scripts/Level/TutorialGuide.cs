using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace WordIsland
{
    /// <summary>
    /// Onboarding from GDD 5.8 and 18.4: an animated hand for level 1 with no text,
    /// and a single line of copy for levels 2 and 3. Never blocks play, and can be
    /// switched off in Settings.
    /// </summary>
    public class TutorialGuide : MonoBehaviour
    {
        RectTransform _root;
        BoardView _board;
        LevelDefinition _level;
        Image _hand;
        CanvasGroup _handGroup;
        GameObject _copyCard;
        bool _finished;

        public static TutorialGuide Create(RectTransform hud, BoardView board, LevelDefinition level)
        {
            if (hud == null || board == null || level == null) return null;
            if (!Settings.ShowTutorial || level.Tutorial <= 0) return null;

            var go = new GameObject("TutorialGuide", typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(hud, false);
            UIFactory.Stretch(rt);

            var guide = go.AddComponent<TutorialGuide>();
            guide._root = rt;
            guide._board = board;
            guide._level = level;
            guide.Build();
            return guide;
        }

        void Build()
        {
            _board.FirstTilePlaced += Finish;

            if (_level.Tutorial == 1) BuildHand();
            else BuildCopy();
        }

        void OnDestroy()
        {
            if (_board != null) _board.FirstTilePlaced -= Finish;
        }

        // ---------------------------------------------------------------- level 1

        void BuildHand()
        {
            _hand = UIFactory.Image(_root, "Hand", UISprites.Hand, Color.white);
            _hand.raycastTarget = false;
            var rt = _hand.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.08f);
            rt.sizeDelta = new Vector2(110f, 110f);

            _handGroup = _hand.gameObject.AddComponent<CanvasGroup>();
            _handGroup.alpha = 0f;
            _handGroup.blocksRaycasts = false;

            StartCoroutine(HandLoop());
        }

        IEnumerator HandLoop()
        {
            yield return new WaitForSeconds(0.8f);

            while (!_finished)
            {
                if (!_board.TutorialPoints(out Vector3 tileLocal, out Vector3 slotLocal))
                {
                    yield return new WaitForSeconds(0.5f);
                    continue;
                }

                Vector2 tileCanvas, slotCanvas;
                if (!TryCanvasPoint(tileLocal, out tileCanvas) || !TryCanvasPoint(slotLocal, out slotCanvas))
                {
                    yield return new WaitForSeconds(0.4f);
                    continue;
                }

                // Fade in over the tile.
                _hand.rectTransform.anchoredPosition = tileCanvas;
                _hand.rectTransform.localScale = Vector3.one;
                float t = 0f;
                while (t < 0.25f && !_finished)
                {
                    t += Time.unscaledDeltaTime;
                    _handGroup.alpha = Mathf.Clamp01(t / 0.25f);
                    yield return null;
                }
                _handGroup.alpha = 1f;

                // Press
                t = 0f;
                while (t < 0.18f && !_finished)
                {
                    t += Time.unscaledDeltaTime;
                    _hand.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, 0.88f, t / 0.18f);
                    yield return null;
                }
                t = 0f;
                while (t < 0.18f && !_finished)
                {
                    t += Time.unscaledDeltaTime;
                    _hand.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.88f, 1f, t / 0.18f);
                    yield return null;
                }

                // Drag along a small arc to the slot.
                const float move = 0.75f;
                t = 0f;
                while (t < move && !_finished)
                {
                    t += Time.unscaledDeltaTime;
                    float k = Tw.Apply(Ease.InOutCubic, t / move);
                    Vector2 from, to;
                    if (TryCanvasPoint(tileLocal, out from) && TryCanvasPoint(slotLocal, out to))
                    {
                        Vector2 p = Vector2.Lerp(from, to, k);
                        p.y += Mathf.Sin(k * Mathf.PI) * 46f;
                        _hand.rectTransform.anchoredPosition = p;
                    }
                    yield return null;
                }

                // Tap the slot.
                Vector2 slotNow;
                if (TryCanvasPoint(slotLocal, out slotNow)) _hand.rectTransform.anchoredPosition = slotNow;
                _hand.rectTransform.localScale = Vector3.one * 1.1f;
                yield return new WaitForSeconds(0.12f);
                _hand.rectTransform.localScale = Vector3.one;

                // Fade out, then wait before repeating.
                t = 0f;
                while (t < 0.3f && !_finished)
                {
                    t += Time.unscaledDeltaTime;
                    _handGroup.alpha = 1f - Mathf.Clamp01(t / 0.3f);
                    yield return null;
                }
                _handGroup.alpha = 0f;

                if (Settings.ReducedMotion) yield return new WaitForSeconds(1.6f);
                else yield return new WaitForSeconds(0.9f);
            }
        }

        bool TryCanvasPoint(Vector3 boardLocal, out Vector2 canvasPoint)
        {
            canvasPoint = Vector2.zero;
            if (_board == null || _board.BoardCamera == null) return false;

            Vector3 world = _board.BoardToWorld(boardLocal);
            Vector3 screen = _board.BoardCamera.WorldToScreenPoint(world);
            if (screen.z < 0f) return false;

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _root, new Vector2(screen.x, screen.y), null, out canvasPoint);
        }

        // ---------------------------------------------------------------- levels 2-3

        void BuildCopy()
        {
            string copy = _level.Tutorial == 2 ? "Fill the slots to spell the word." : "Bonus words earn extra coins.";

            _copyCard = UIFactory.Card(_root, "TutorialCopy", Palette.UiCream, 14).gameObject;
            var cardRt = _copyCard.GetComponent<RectTransform>();
            UIFactory.Anchor(cardRt, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -78), new Vector2(560, 58));

            var label = UIFactory.Text(_copyCard.transform, copy, 24, Palette.Ink, true);
            UIFactory.Stretch(label.rectTransform, 16, 0, 16, 0);

            var group = _copyCard.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            Tw.Fade(group, 1f, 0.25f);
            Tw.Delay(5.5f, () =>
            {
                if (_copyCard != null) Tw.Fade(_copyCard.GetComponent<CanvasGroup>(), 0f, 0.4f,
                    () => { if (_copyCard != null) Destroy(_copyCard); });
            });
        }

        void Finish()
        {
            _finished = true;
            StopAllCoroutines();
            if (_hand != null)
            {
                var group = _hand.GetComponent<CanvasGroup>();
                if (group != null) Tw.Fade(group, 0f, 0.2f, () => { if (_hand != null) Destroy(_hand.gameObject); });
            }
            if (_copyCard != null) Destroy(_copyCard);
            Destroy(gameObject, 0.5f);
        }
    }
}
