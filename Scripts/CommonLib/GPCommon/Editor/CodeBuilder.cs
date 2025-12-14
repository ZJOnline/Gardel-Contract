using System;
using UnityEngine;
using System.Collections;
using System.Text;

namespace GPCommon
{
    public class CodeBuilder
    {
        protected StringBuilder sb = new StringBuilder();

        private int _bracket;

        public void AppendFormat(string s, params object[] args)
        {
            AppendLine(string.Format(s, args));
        }

        public void WrapBracket(string title, Action action, bool endWithSemicolon = false)
        {
            AppendLine(title);
            AppendLine("{");
            _bracket++;
            action();
            _bracket--;
            AppendLine(endWithSemicolon ? "};" : "}");
            LineFeed();
        }

        public void LineFeed()
        {
            sb.AppendLine("");
        }

        public void AppendLine(string s)
        {
            sb.AppendLine(" ".ToRepeatStr(_bracket * 4) + s);
        }

        public override string ToString()
        {
            return sb.ToString();
        }
    }
}