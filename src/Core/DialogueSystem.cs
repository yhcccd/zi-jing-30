using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Hk30Game.Core
{
    /// <summary>对话系统：打字机 / 选项 / 旗标 / 动作派发</summary>
    public class DialogueSystem
    {
        private readonly Game1 _g;
        public bool Active { get; private set; }
        public DialogueNode Node { get; private set; }
        public string NodeId { get; private set; }
        public int CharCount { get; private set; }      // 打字机已显示字数
        public int SelectedOption { get; private set; }
        public bool TypingDone => Node == null || CharCount >= Node.Text.Length;
        public Action<string> OnAction { get; set; }
        public Action OnClosed { get; set; }

        private float _typeTimer;
        private const float CharsPerSecond = 28f;

        public DialogueSystem(Game1 g) { _g = g; }

        public void Start(string nodeId)
        {
            var node = _g.Data.GetNode(nodeId);
            if (node == null) { Close(); return; }
            NodeId = nodeId;
            Node = node;
            CharCount = 0;
            SelectedOption = 0;
            _typeTimer = 0;
            Active = true;
            _g.State.SetFlags(node.Flags);
            if (!string.IsNullOrEmpty(node.Action)) OnAction?.Invoke(node.Action);
        }

        public void Close()
        {
            Active = false;
            Node = null;
            NodeId = null;
            OnClosed?.Invoke();
        }

        public void Update(GameTime gt)
        {
            if (!Active || Node == null) return;
            var input = _g.Input;
            float dt = (float)gt.ElapsedGameTime.TotalSeconds;

            if (!TypingDone)
            {
                _typeTimer += dt * CharsPerSecond;
                CharCount = Math.Min(Node.Text.Length, (int)_typeTimer);
            }

            bool hasOptions = Node.Options != null && Node.Options.Count > 0;
            if (TypingDone && hasOptions)
            {
                if (input.Pressed(Keys.Up)) SelectedOption = (SelectedOption + Node.Options.Count - 1) % Node.Options.Count;
                if (input.Pressed(Keys.Down)) SelectedOption = (SelectedOption + 1) % Node.Options.Count;
            }

            if (input.AnyPressed(Keys.E, Keys.Enter) || (input.Pressed(Keys.Space) && !hasOptions))
            {
                if (!TypingDone) { CharCount = Node.Text.Length; return; }
                if (hasOptions)
                {
                    var opt = Node.Options[SelectedOption];
                    _g.State.SetFlags(opt.Flags);
                    if (!string.IsNullOrEmpty(opt.Action)) OnAction?.Invoke(opt.Action);
                    if (!string.IsNullOrEmpty(opt.Next)) Start(opt.Next);
                    else Close();
                }
                else if (!string.IsNullOrEmpty(Node.Next)) Start(Node.Next);
                else Close();
            }
        }

        public string VisibleText => Node == null ? "" : Node.Text.Substring(0, Math.Min(CharCount, Node.Text.Length));
    }
}