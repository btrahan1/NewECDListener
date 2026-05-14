using System;
using System.Collections.Generic;

namespace SMFileParsingCore
{
    public static class JsonLogParser
    {
        /// <summary>
        /// Parses a single line of Radiant JSON log.
        /// Handles both new format (SourceContext, rpos_nn) and old format (module, @rpos_nn).
        /// </summary>
        /// <param name="line">The JSON line from the log file</param>
        /// <returns>TouchActivityMessage if match found, else null</returns>
        public static TouchActivityMessage ParseLine(string line)
        {
            if (string.IsNullOrEmpty(line)) return null;

            // We only care about TOUCH_ACTIVITY for now
            // New system uses "SourceContext":"TOUCH_ACTIVITY"
            // Old system uses "module":"TOUCH_ACTIVITY"
            bool isTouch = line.Contains("\"SourceContext\":\"TOUCH_ACTIVITY\"") || 
                           line.Contains("\"module\":\"TOUCH_ACTIVITY\"");

            if (!isTouch)
                return null;

            string messageText = ExtractStringValue(line, "\"@mt\":");
            
            // New system uses "rpos_nn", old system uses "@rpos_nn"
            string nodeIdStr = ExtractJsonValue(line, "\"rpos_nn\":");
            if (string.IsNullOrEmpty(nodeIdStr))
            {
                nodeIdStr = ExtractJsonValue(line, "\"@rpos_nn\":");
            }

            if (string.IsNullOrEmpty(messageText))
                return null;

            int nodeId = 0;
            int.TryParse(nodeIdStr, out nodeId);

            var msg = new TouchActivityMessage
            {
                NodeID = nodeId,
                ModuleName = "TOUCH_ACTIVITY",
                MessageText = messageText
            };

            var finder = new RecyclerCashButtonFinder(messageText);
            msg.RecyclerCashButton = finder.Find();

            return msg;
        }

        private static string ExtractStringValue(string json, string key)
        {
            int keyIndex = json.IndexOf(key);
            if (keyIndex == -1) return null;

            int valueStart = json.IndexOf("\"", keyIndex + key.Length);
            if (valueStart == -1) return null;

            valueStart++; // Skip the opening quote

            // Find closing quote, handling escaped quotes \"
            int valueEnd = -1;
            for (int i = valueStart; i < json.Length; i++)
            {
                if (json[i] == '"' && json[i - 1] != '\\')
                {
                    valueEnd = i;
                    break;
                }
            }

            if (valueEnd == -1) return null;

            string rawValue = json.Substring(valueStart, valueEnd - valueStart);
            
            // Unescape common JSON escapes
            return rawValue.Replace("\\\"", "\"").Replace("\\\\", "\\");
        }

        private static string ExtractJsonValue(string json, string key)
        {
            int keyIndex = json.IndexOf(key);
            if (keyIndex == -1) return null;

            int valueStart = keyIndex + key.Length;
            
            // Skip whitespace or colons if present (usually key ends in ':')
            while (valueStart < json.Length && (json[valueStart] == ' ' || json[valueStart] == ':'))
            {
                valueStart++;
            }

            if (valueStart >= json.Length) return null;

            // Find end of value (comma or closing brace)
            int valueEnd = json.IndexOfAny(new char[] { ',', '}' }, valueStart);
            if (valueEnd == -1) return null;

            return json.Substring(valueStart, valueEnd - valueStart).Trim().Replace("\"", "");
        }
    }
}
