using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace WordIsland
{
    public class SlotState
    {
        public char Letter;
        public int TileIndex = -1;
        public GameObject Frame;
        public GameObject Hint;
        public bool Filled => TileIndex >= 0;
    }

    public class WordRowView
    {
        public int Index;
        public string Target;
        public float Y;
        public GameObject Root;
        public readonly List<SlotState> Slots = new List<SlotState>();
        public bool Completed;

        public string CurrentWord
        {
            get
            {
                var chars = new char[Slots.Count];
                for (int i = 0; i < Slots.Count; i++) chars[i] = char.ToUpperInvariant(Slots[i].Letter);
                return new string(chars);
            }
        }

        public bool Full
        {
            get
            {
                for (int i = 0; i < Slots.Count; i++) if (!Slots[i].Filled) return false;
                return true;
            }
        }

        public int EmptyCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < Slots.Count; i++) if (!Slots[i].Filled) n++;
                return n;
            }
        }

        public float SlotX(int index)
        {
            float width = BoardStyle.RowWidth(Target.Length);
            return -width * 0.5f + BoardStyle.SlotSize * 0.5f + index * (BoardStyle.SlotSize + BoardStyle.SlotGap);
        }
    }

    /// <summary>
    /// The physical letter board: wooden tray, slot rows and draggable tiles, rendered by
    /// the board camera in the lower part of the screen.
    /// </summary>
    public class BoardView : MonoBehaviour
    {
        public event Action<int, string> WordCompleted;
        public event Action<string> BonusWordFound;
        public event Action AllWordsCompleted;
        public event Action InvalidWord;
        public event Action<char> TilePickedUp;

        LevelDefinition _level;
        Camera _cam;
        Transform _boardRoot;
        Transform _rowRoot;
        Transform _tileRoot;

        readonly List<WordRowView> _rows = new List<WordRowView>();
        readonly List<LetterTileView> _tiles = new List<LetterTileView>();
        readonly List<LetterTileView> _tray = new List<LetterTileView>();

        GameObject _backdrop;
        GameObject _trayPlate;

        LetterTileView _dragging;
        LetterTileView _selected;
        Vector3 _dragOffset;
        Vector2 _pointerDown;
        bool _moved;

        public bool Locked { get; set; }
        public int CompletedWords { get; private set; }
        public bool IsComplete => CompletedWords >= _rows.Count;
        public int RowCount => _rows.Count;
        public float ContentHeight { get; private set; }
        public float ContentWidth { get; private set; }
        public LevelDefinition Level => _level;
        public Camera BoardCamera => _cam;

        public event System.Action FirstTilePlaced;
        bool _firstTilePlaced;

        /// <summary>World position of a board-local point, used by the tutorial hand.</summary>
        public Vector3 BoardToWorld(Vector3 boardLocal) => _boardRoot.TransformPoint(boardLocal);

        /// <summary>Board-local points for the first tray tile and the slot it belongs in.</summary>
        public bool TutorialPoints(out Vector3 tileLocal, out Vector3 slotLocal)
        {
            tileLocal = Vector3.zero;
            slotLocal = Vector3.zero;
            if (_rows.Count == 0) return false;

            var row = _rows[0];
            if (row.Completed) return false;

            int slot = -1;
            for (int i = 0; i < row.Slots.Count; i++)
                if (!row.Slots[i].Filled) { slot = i; break; }
            if (slot < 0) return false;

            char needed = char.ToLowerInvariant(row.Target[slot]);
            LetterTileView pick = null;
            for (int i = 0; i < _tiles.Count; i++)
            {
                var tile = _tiles[i];
                if (tile.RowIndex >= 0) continue;
                if (char.ToLowerInvariant(tile.Letter) == needed) { pick = tile; break; }
            }
            if (pick == null) return false;

            tileLocal = pick.transform.localPosition;
            slotLocal = new Vector3(row.SlotX(slot), row.Y, -0.02f);
            return true;
        }

        public static BoardView Create(LevelDefinition level, Camera boardCamera, Transform parent)
        {
            var go = new GameObject("BoardView");
            go.transform.SetParent(parent, false);
            go.transform.position = new Vector3(0f, -200f, 0f);
            var view = go.AddComponent<BoardView>();
            view.Build(level, boardCamera);
            return view;
        }

        void Build(LevelDefinition level, Camera cam)
        {
            _level = level;
            _cam = cam;
            _boardRoot = transform;

            _rowRoot = new GameObject("Rows").transform;
            _rowRoot.SetParent(_boardRoot, false);
            _tileRoot = new GameObject("Tiles").transform;
            _tileRoot.SetParent(_boardRoot, false);

            BuildBackdrop();
            BuildRows();
            BuildTray();
            FitCamera();
        }

        // ---------------------------------------------------------------- layout

        void BuildBackdrop()
        {
            int rows = Mathf.Max(1, _level.Targets.Length);
            float widest = 0f;
            for (int i = 0; i < _level.Targets.Length; i++)
                widest = Mathf.Max(widest, BoardStyle.RowWidth(_level.Targets[i].Length));

            ContentWidth = Mathf.Max(widest, 7.4f) + 1.5f;
            TrayHeight = TrayRows() > 1 ? 1.95f : 1.02f;
            ContentHeight = rows * BoardStyle.RowHeight + BoardStyle.TrayGap + TrayHeight + TopPad + BottomPad;

            var mb = new MeshBuilder();
            float panelHeight = ContentHeight + 1.8f;
            mb.AddBox(new Vector3(0, 0, 0.42f), new Vector3(PanelWidth, panelHeight, 0.28f),
                Palette.Hex("C69B6B"), Quaternion.identity);
            mb.AddBox(new Vector3(0, 0, 0.3f), new Vector3(PanelWidth - 0.2f, panelHeight - 0.2f, 0.06f),
                Palette.Hex("F8EEDC"), Quaternion.identity);
            // Table lip so the panel reads as the edge of a wooden table.
            mb.AddBox(new Vector3(0, ContentHeight * 0.5f + 0.78f, 0.36f), new Vector3(PanelWidth, 0.22f, 0.42f),
                Palette.Hex("A97142"), Quaternion.identity);
            mb.AddBox(new Vector3(0, ContentHeight * 0.5f + 0.92f, 0.34f), new Vector3(PanelWidth, 0.1f, 0.3f),
                Palette.Hex("C69B6B"), Quaternion.identity);
            _backdrop = ArtLibrary.MeshObject("BoardBackdrop", mb.Build("MESH_BoardBackdrop"), _boardRoot);
        }

        /// <summary>The board surface spans the whole screen width so the panel reads as a table edge.</summary>
        const float PanelWidth = 30f;

        float TrayHeight = 1.02f;
        const float TopPad = 0.32f;
        const float BottomPad = 0.16f;

        int TrayRows() => _level.Bank.Length > 10 ? 2 : 1;

        void BuildRows()
        {
            float rows = _level.Targets.Length;
            float top = ContentHeight * 0.5f - TopPad - BoardStyle.RowHeight * 0.5f;

            for (int i = 0; i < _level.Targets.Length; i++)
            {
                var row = new WordRowView
                {
                    Index = i,
                    Target = _level.Targets[i].ToUpperInvariant(),
                    Y = top - i * BoardStyle.RowHeight
                };
                row.Root = new GameObject("Row_" + (i + 1));
                row.Root.transform.SetParent(_rowRoot, false);
                row.Root.transform.localPosition = new Vector3(0, row.Y, 0);

                for (int s = 0; s < row.Target.Length; s++)
                {
                    var slot = new SlotState { Letter = ' ' };
                    var frame = CreateSlotFrame(row.Root.transform, row.SlotX(s));
                    slot.Frame = frame;
                    row.Slots.Add(slot);
                }

                _rows.Add(row);
            }
        }

        GameObject CreateSlotFrame(Transform parent, float x)
        {
            var mb = new MeshBuilder();
            mb.AddBox(Vector3.zero, new Vector3(BoardStyle.SlotSize * 0.94f, BoardStyle.SlotSize * 0.94f, 0.06f),
                Palette.Hex("C4AC84"), Quaternion.identity);
            mb.AddBox(new Vector3(0, 0, -0.02f), new Vector3(BoardStyle.SlotSize * 0.76f, BoardStyle.SlotSize * 0.76f, 0.04f),
                Palette.Hex("9C8459"), Quaternion.identity);
            var go = ArtLibrary.MeshObject("Slot", mb.Build("MESH_Slot"), parent);
            go.transform.localPosition = new Vector3(x, 0, 0.06f);
            return go;
        }

        void BuildTray()
        {
            _tray.Clear();
            _tiles.Clear();

            string bank = _level.Bank;
            for (int i = 0; i < bank.Length; i++)
            {
                var tile = LetterTileView.Create(_tileRoot, bank[i]);
                _tray.Add(tile);
                _tiles.Add(tile);
            }

            RelayoutTray();
        }

        float _trayY;

        /// <summary>
        /// Lays out every tile currently in the tray and sizes the wooden plate to match.
        /// Long trays wrap onto a second row, so extra letters can never hang off the edge.
        /// </summary>
        void RelayoutTray()
        {
            int count = Mathf.Max(1, _tray.Count);
            int rows = count > 10 ? 2 : 1;
            int perRow = Mathf.CeilToInt(count / (float)rows);
            float spacing = Mathf.Min(BoardStyle.SlotSize + 0.06f, (ContentWidth - 1.2f) / Mathf.Max(1, perRow));
            float trayWidth = Mathf.Max(2.6f, (perRow - 1) * spacing + BoardStyle.SlotSize + 0.55f);
            float trayHeight = rows > 1 ? 1.95f : 1.02f;

            float lastRowY = _rows.Count > 0 ? _rows[_rows.Count - 1].Y : 0f;
            _trayY = lastRowY - BoardStyle.RowHeight * 0.5f - BoardStyle.TrayGap - trayHeight * 0.5f;

            RebuildTrayPlate(trayWidth, trayHeight);

            float rowGap = rows > 1 ? 0.48f : 0f;
            for (int i = 0; i < _tray.Count; i++)
            {
                int row = i / perRow;
                int col = i % perRow;
                int inRow = Mathf.Min(perRow, _tray.Count - row * perRow);
                float width = (inRow - 1) * spacing;
                float y = _trayY + (rows > 1 ? (row == 0 ? rowGap : -rowGap) : 0f);
                var home = new Vector3(-width * 0.5f + col * spacing, y, -0.06f);

                var tile = _tray[i];
                tile.Home = home;
                if (tile.RowIndex < 0) tile.Place(home, false);
            }

            // If the tray grew, frame the board again so the second row stays on screen.
            ContentHeight = Mathf.Max(ContentHeight,
                _rows.Count * BoardStyle.RowHeight + BoardStyle.TrayGap + trayHeight + TopPad + BottomPad);
            FitCamera();
        }

        void RebuildTrayPlate(float width, float height)
        {
            if (_trayPlate != null) Destroy(_trayPlate);

            var mb = new MeshBuilder();
            mb.AddBox(Vector3.zero, new Vector3(width, height, 0.3f), Palette.Wood, Quaternion.identity);
            mb.AddBox(new Vector3(0, 0.06f, 0.22f), new Vector3(width - 0.22f, height - 0.16f, 0.14f),
                Palette.WoodDark, Quaternion.identity);
            mb.AddBox(new Vector3(0, -height * 0.5f + 0.08f, -0.02f), new Vector3(width - 0.1f, 0.1f, 0.34f),
                Palette.WoodLight, Quaternion.identity);
            _trayPlate = ArtLibrary.MeshObject("Tray", mb.Build("MESH_Tray"), _boardRoot);
            _trayPlate.transform.localPosition = new Vector3(0, _trayY, 0.1f);
        }

        public void FitCamera()
        {
            if (_cam == null) return;
            float viewportHeight = Mathf.Max(0.05f, _cam.rect.height);
            float aspect = Screen.width / Mathf.Max(1f, Screen.height * viewportHeight);
            float neededHeight = (ContentHeight + 0.35f) * 0.5f;
            float neededWidth = (ContentWidth + 0.8f) / (2f * Mathf.Max(0.1f, aspect));
            _cam.orthographicSize = Mathf.Max(2.1f, Mathf.Max(neededHeight, neededWidth));
        }

        // ---------------------------------------------------------------- input

        void Update()
        {
            if (_cam == null) return;

            Vector3 point;
            if (!TryPointer(out point))
            {
                if (_dragging != null) DropDragging(null, -1);
                return;
            }

            if (Input.GetMouseButtonDown(0))
            {
                OnPress(point);
            }
            else if (Input.GetMouseButton(0) && _dragging != null)
            {
                Vector2 delta = (Vector2)Input.mousePosition - _pointerDown;
                if (delta.sqrMagnitude > 16f) _moved = true;
                _dragging.transform.localPosition = point + _dragOffset + new Vector3(0, 0, -BoardStyle.LiftHeight);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                OnRelease(point);
            }
        }

        bool TryPointer(out Vector3 boardPoint)
        {
            boardPoint = Vector3.zero;
            Vector3 screen = Input.mousePosition;
            if (!_cam.pixelRect.Contains(screen)) return false;

            Ray ray = _cam.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.forward, _boardRoot.position - Vector3.forward * 0.1f);
            if (!plane.Raycast(ray, out float distance)) return false;

            Vector3 world = ray.GetPoint(distance);
            boardPoint = _boardRoot.InverseTransformPoint(world);
            return true;
        }

        void OnPress(Vector3 point)
        {
            if (Locked) return;
            _pointerDown = Input.mousePosition;
            _moved = false;

            var tile = FindTile(point);
            if (tile != null)
            {
                _selected = null;
                foreach (var t in _tiles) t.SetSelected(false);

                _dragging = tile;
                _dragOffset = tile.transform.localPosition - point;
                tile.transform.localScale = Vector3.one * 1.1f;
                TilePickedUp?.Invoke(tile.Letter);
                return;
            }

            int row, slot;
            if (FindSlot(point, out row, out slot))
            {
                var state = _rows[row].Slots[slot];
                if (state.Filled)
                {
                    // Pick the filled tile back up.
                    var existing = _tiles[state.TileIndex];
                    state.TileIndex = -1;
                    state.Letter = ' ';
                    ShowHint(state, true);
                    _dragging = existing;
                    _dragOffset = existing.transform.localPosition - point;
                    existing.transform.localScale = Vector3.one * 1.1f;
                    TilePickedUp?.Invoke(existing.Letter);
                }
                else if (_selected != null)
                {
                    PlaceTile(_selected, row, slot);
                    _selected.SetSelected(false);
                    _selected = null;
                }
            }
        }

        void OnRelease(Vector3 point)
        {
            if (_dragging == null) return;

            var tile = _dragging;
            _dragging = null;

            if (!_moved)
            {
                // Tap-to-place: select the tile and wait for a slot tap.
                tile.transform.localScale = Vector3.one * 1.08f;
                tile.transform.localPosition = tile.Home;
                tile.SetSelected(true);
                _selected = tile;
                return;
            }

            int row, slot;
            if (FindSlot(point, out row, out slot) && !_rows[row].Slots[slot].Filled)
            {
                PlaceTile(tile, row, slot);
            }
            else
            {
                ReturnTile(tile);
            }
        }

        void DropDragging(Transform ignore, int slot)
        {
            if (_dragging != null) ReturnTile(_dragging);
            _dragging = null;
        }

        LetterTileView FindTile(Vector3 point)
        {
            LetterTileView best = null;
            float bestDist = BoardStyle.SlotSize * 0.85f;
            float bestZ = float.MaxValue;

            for (int i = 0; i < _tiles.Count; i++)
            {
                var tile = _tiles[i];
                if (tile == null || tile.RowIndex >= 0) continue;
                Vector2 d = new Vector2(tile.transform.localPosition.x - point.x, tile.transform.localPosition.y - point.y);
                float dist = d.magnitude;
                if (dist < bestDist || (Mathf.Approximately(dist, bestDist) && tile.transform.localPosition.z < bestZ))
                {
                    best = tile;
                    bestDist = dist;
                    bestZ = tile.transform.localPosition.z;
                }
            }
            return best;
        }

        bool FindSlot(Vector3 point, out int rowIndex, out int slotIndex)
        {
            rowIndex = -1;
            slotIndex = -1;
            float best = BoardStyle.SlotSize * 0.75f;

            for (int r = 0; r < _rows.Count; r++)
            {
                var row = _rows[r];
                if (row.Completed) continue;
                for (int s = 0; s < row.Slots.Count; s++)
                {
                    var pos = new Vector3(row.SlotX(s), row.Y, 0f);
                    float d = Vector2.Distance(new Vector2(point.x, point.y), new Vector2(pos.x, pos.y));
                    if (d < best)
                    {
                        best = d;
                        rowIndex = r;
                        slotIndex = s;
                    }
                }
            }
            return rowIndex >= 0;
        }

        // ---------------------------------------------------------------- placement

        void PlaceTile(LetterTileView tile, int rowIndex, int slotIndex)
        {
            var row = _rows[rowIndex];
            var state = row.Slots[slotIndex];
            state.TileIndex = _tiles.IndexOf(tile);
            state.Letter = tile.Letter;
            ShowHint(state, false);
            tile.RowIndex = rowIndex;
            tile.SlotIndex = slotIndex;

            Vector3 pos = new Vector3(row.SlotX(slotIndex), row.Y, -0.02f);
            tile.transform.localPosition = pos;
            tile.transform.localScale = Vector3.one;
            tile.SetSelected(false);

            if (!_firstTilePlaced)
            {
                _firstTilePlaced = true;
                FirstTilePlaced?.Invoke();
            }

            if (row.Full) CheckRow(row);
        }

        void ReturnTile(LetterTileView tile)
        {
            if (tile.RowIndex >= 0 && tile.SlotIndex >= 0)
            {
                var row = _rows[tile.RowIndex];
                var state = row.Slots[tile.SlotIndex];
                if (state.Filled) { state.TileIndex = -1; state.Letter = ' '; }
                ShowHint(state, true);
            }
            tile.RowIndex = -1;
            tile.SlotIndex = -1;
            tile.SetSelected(false);
            tile.transform.localScale = Vector3.one;
            tile.SnapTo(tile.Home, 0.14f);
        }

        void CheckRow(WordRowView row)
        {
            string word = row.CurrentWord;
            if (IsTargetWord(row, word))
            {
                CompleteRow(row);
                return;
            }

            if (WordDictionary.Instance != null && WordDictionary.Instance.Contains(word) && word.Length >= 3)
            {
                BonusWordFound?.Invoke(word.ToUpperInvariant());
                ClearRow(row, Palette.Accent, 0.25f);
                return;
            }

            InvalidWord?.Invoke();
            StartCoroutine(FailRow(row));
        }

        /// <summary>
        /// Rows only show a word length, so the player cannot tell which target belongs to which
        /// row. Any uncompleted target of the same length is therefore accepted in whichever row
        /// it was typed; the two rows simply swap targets so hints stay correct.
        /// </summary>
        bool IsTargetWord(WordRowView row, string word)
        {
            if (string.Equals(word, row.Target, StringComparison.OrdinalIgnoreCase)) return true;

            for (int i = 0; i < _rows.Count; i++)
            {
                var other = _rows[i];
                if (other == row || other.Completed) continue;
                if (other.Slots.Count != row.Slots.Count) continue;
                if (!string.Equals(word, other.Target, StringComparison.OrdinalIgnoreCase)) continue;

                string previous = row.Target;
                row.Target = other.Target;
                other.Target = previous;
                return true;
            }
            return false;
        }

        System.Collections.IEnumerator FailRow(WordRowView row)
        {
            Locked = true;
            var rt = row.Root.transform;
            Vector3 origin = rt.localPosition;
            float t = 0f;
            float duration = Settings.ReducedMotion ? 0.05f : 0.35f;
           while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float falloff = 1f - Mathf.Clamp01(t / duration);
                rt.localPosition = origin + new Vector3(Mathf.Sin(t * 70f) * 0.06f * falloff, 0, 0);
                yield return null;
            }
            rt.localPosition = origin;

            for (int s = 0; s < row.Slots.Count; s++)
            {
                var state = row.Slots[s];
                if (!state.Filled) continue;
                var tile = _tiles[state.TileIndex];
                state.TileIndex = -1;
                state.Letter = ' ';
                ShowHint(state, true);
                tile.RowIndex = -1;
                tile.SlotIndex = -1;
                tile.SnapTo(tile.Home, 0.16f);
            }
            Locked = false;
        }

        void ClearRow(WordRowView row, Color flash, float delay)
        {
            StartCoroutine(ClearRowRoutine(row, flash, delay));
        }

        System.Collections.IEnumerator ClearRowRoutine(WordRowView row, Color flash, float delay)
        {
            for (int s = 0; s < row.Slots.Count; s++)
            {
                if (!row.Slots[s].Filled) continue;
                _tiles[row.Slots[s].TileIndex].SetTint(flash);
            }
            yield return new WaitForSeconds(delay);
            for (int s = 0; s < row.Slots.Count; s++)
            {
                var state = row.Slots[s];
                if (!state.Filled) continue;
                var tile = _tiles[state.TileIndex];
                tile.ClearTint();
                state.TileIndex = -1;
                state.Letter = ' ';
                ShowHint(state, true);
                tile.RowIndex = -1;
                tile.SlotIndex = -1;
                tile.SnapTo(tile.Home, 0.16f);
            }
        }

        void CompleteRow(WordRowView row)
        {
            row.Completed = true;
            CompletedWords++;

            for (int s = 0; s < row.Slots.Count; s++)
            {
                var state = row.Slots[s];
                if (!state.Filled) continue;
                var tile = _tiles[state.TileIndex];
                CreateLockedLetter(row, s, tile.Letter);
                state.TileIndex = -1;
                ShowHint(state, false);
                tile.RowIndex = -1;
                tile.SlotIndex = -1;
                tile.SnapTo(tile.Home, 0.2f);
            }

            WordCompleted?.Invoke(row.Index, row.Target);
            if (IsComplete) AllWordsCompleted?.Invoke();
        }

        void CreateLockedLetter(WordRowView row, int slot, char letter)
        {
            var go = new GameObject("LockedLetter");
            go.transform.SetParent(row.Root.transform, false);
            go.transform.localPosition = new Vector3(row.SlotX(slot), 0, -0.03f);
            go.AddComponent<MeshFilter>().sharedMesh = LetterTileView.TileMesh;

            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = ArtLibrary.World;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            var mb = new MaterialPropertyBlock();
            mb.SetColor("_BaseColor", Palette.Success);
            mr.SetPropertyBlock(mb);

            var textGo = new GameObject("Letter");
            textGo.transform.SetParent(go.transform, false);
            textGo.transform.localPosition = new Vector3(0, 0.01f, -BoardStyle.TileDepth * 0.5f - 0.02f);
            textGo.transform.localRotation = Quaternion.identity;

            var tmp = textGo.AddComponent<TextMeshPro>();
            tmp.font = UIFonts.Heading;
            tmp.text = char.ToUpperInvariant(letter).ToString();
            tmp.fontSize = 72f;
            tmp.color = Palette.Ink;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.rectTransform.sizeDelta = new Vector2(100f, 100f);
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.ForceMeshUpdate();
            Vector2 preferred = tmp.GetPreferredValues();
            textGo.transform.localScale = Vector3.one * (BoardStyle.SlotSize * 0.95f / Mathf.Max(1f, preferred.y));

            var frameGo = row.Slots[slot].Frame;
            if (frameGo != null) frameGo.SetActive(false);
        }

        // ---------------------------------------------------------------- assists

        /// <summary>Places the next needed letter of a row. Returns false when nothing could be placed.</summary>
        public bool RevealNextLetter(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= _rows.Count) return false;
            var row = _rows[rowIndex];
            if (row.Completed) return false;

            int slot = -1;
            for (int i = 0; i < row.Slots.Count; i++)
                if (!row.Slots[i].Filled) { slot = i; break; }
            if (slot < 0) return false;

            char needed = char.ToLowerInvariant(row.Target[slot]);

            LetterTileView pick = null;
            for (int i = 0; i < _tiles.Count; i++)
            {
                var t = _tiles[i];
                if (t.RowIndex >= 0) continue;
                if (char.ToLowerInvariant(t.Letter) == needed) { pick = t; break; }
            }
            if (pick == null) return false;

            PlaceTile(pick, rowIndex, slot);
            StartCoroutine(FlashTile(pick, Palette.Accent));
            return true;
        }

        /// <summary>Same as RevealNextLetter, but the tile visibly slides in from the tray.</summary>
        public bool RevealNextLetterAnimated(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= _rows.Count) return false;
            var row = _rows[rowIndex];
            if (row.Completed) return false;

            int slot = -1;
            for (int i = 0; i < row.Slots.Count; i++)
                if (!row.Slots[i].Filled) { slot = i; break; }
            if (slot < 0) return false;

            char needed = char.ToLowerInvariant(row.Target[slot]);
            LetterTileView pick = null;
            for (int i = 0; i < _tiles.Count; i++)
            {
                var t = _tiles[i];
                if (t.RowIndex >= 0) continue;
                if (char.ToLowerInvariant(t.Letter) == needed) { pick = t; break; }
            }
            if (pick == null) return false;

            Vector3 from = pick.transform.localPosition;
            PlaceTile(pick, rowIndex, slot);
            if (pick.RowIndex < 0) return true;
            Vector3 to = pick.transform.localPosition;

            pick.transform.localPosition = from;
            StartCoroutine(SlideTile(pick, from, to, 0.22f));
            StartCoroutine(FlashTile(pick, Palette.Accent));
            return true;
        }

        System.Collections.IEnumerator SlideTile(LetterTileView tile, Vector3 from, Vector3 to, float duration)
        {
            float time = 0f;
            while (time < duration && tile != null)
            {
                time += Time.unscaledDeltaTime;
                tile.transform.localPosition = Vector3.Lerp(from, to,
                    Tw.Apply(Ease.OutCubic, time / duration));
                yield return null;
            }
            if (tile != null) tile.transform.localPosition = to;
        }

        System.Collections.IEnumerator FlashTile(LetterTileView tile, Color color)
        {
            tile.SetTint(color);
            yield return new WaitForSeconds(0.35f);
            tile.ClearTint();
        }

        /// <summary>
        /// Shows one random letter of a row as a faint ghost in its slot. The first two positions
        /// are skipped while later slots are free, and the player still has to place the tile.
        /// </summary>
        public bool RevealHint(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= _rows.Count) return false;
            var row = _rows[rowIndex];
            if (row.Completed) return false;

            var candidates = new List<int>();
            for (int i = 2; i < row.Slots.Count; i++)
            {
                var state = row.Slots[i];
                if (state.Filled || state.Hint != null) continue;
                candidates.Add(i);
            }
            if (candidates.Count == 0) return false;

            int slot = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            ShowHintLetter(row, slot, row.Target[slot]);
            return true;
        }

        void ShowHintLetter(WordRowView row, int slot, char letter)
        {
            var state = row.Slots[slot];
            if (state.Hint != null) return;

            var go = new GameObject("HintLetter_" + slot);
            go.transform.SetParent(row.Root.transform, false);
            go.transform.localPosition = new Vector3(row.SlotX(slot), 0.01f, -0.09f);

            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = UIFonts.Heading;
            tmp.text = char.ToUpperInvariant(letter).ToString();
            tmp.fontSize = 72f;
            var color = Palette.UiCream;
            color.a = 0.45f;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.rectTransform.sizeDelta = new Vector2(100f, 100f);
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.ForceMeshUpdate();
            Vector2 preferred = tmp.GetPreferredValues();
            go.transform.localScale = Vector3.one * (BoardStyle.SlotSize * 0.95f / Mathf.Max(1f, preferred.y));

            state.Hint = go;
        }

        static void ShowHint(SlotState state, bool visible)
        {
            if (state.Hint != null) state.Hint.SetActive(visible);
        }

        public void ShuffleTray()
        {
            var pool = new List<LetterTileView>();
            for (int i = 0; i < _tiles.Count; i++)
                if (_tiles[i].RowIndex < 0) pool.Add(_tiles[i]);

            var rnd = new System.Random(Environment.TickCount);
            var homes = new List<Vector3>();
            for (int i = 0; i < pool.Count; i++) homes.Add(pool[i].Home);

            for (int i = homes.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (homes[i], homes[j]) = (homes[j], homes[i]);
            }

            for (int i = 0; i < pool.Count; i++)
            {
                pool[i].Home = homes[i];
                pool[i].SnapTo(homes[i], 0.22f);
            }
        }

        public bool CanAddExtraLetter => _tray.Count < BoardStyle.MaxTrayTiles;

        public bool AddExtraLetter(char letter)
        {
            if (!CanAddExtraLetter) return false;

            var tile = LetterTileView.Create(_tileRoot, letter);
            _tiles.Add(tile);
            _tray.Add(tile);
            RelayoutTray();
            return true;
        }

        public void SetAllTilesVisible(bool visible)
        {
            for (int i = 0; i < _tiles.Count; i++) _tiles[i].gameObject.SetActive(visible);
        }

        public void ReleaseSelection()
        {
            _selected = null;
            _dragging = null;
            for (int i = 0; i < _tiles.Count; i++) _tiles[i].SetSelected(false);
        }

        public int FirstIncompleteRow()
        {
            for (int i = 0; i < _rows.Count; i++) if (!_rows[i].Completed) return i;
            return -1;
        }

        /// <summary>QA helper: spells a word into a row using tray tiles.</summary>
        public bool DebugFillRow(int rowIndex, string word)
        {
            if (rowIndex < 0 || rowIndex >= _rows.Count || string.IsNullOrEmpty(word)) return false;
            var row = _rows[rowIndex];
            if (row.Completed || word.Length != row.Slots.Count) return false;

            for (int i = 0; i < word.Length; i++)
            {
                char needed = char.ToLowerInvariant(word[i]);
                LetterTileView pick = null;
                for (int t = 0; t < _tiles.Count; t++)
                {
                    var tile = _tiles[t];
                    if (tile.RowIndex >= 0) continue;
                    if (char.ToLowerInvariant(tile.Letter) == needed) { pick = tile; break; }
                }
                if (pick == null) return false;
                PlaceTile(pick, rowIndex, i);
            }
            return true;
        }

        public void PulseRow(int index)
        {
            if (index < 0 || index >= _rows.Count) return;
            Tw.Scale(_rows[index].Root.transform, Vector3.one * 1.04f, 0.12f, Ease.OutQuad,
                () => Tw.Scale(_rows[index].Root.transform, Vector3.one, 0.18f, Ease.OutBack));
        }
    }
}
