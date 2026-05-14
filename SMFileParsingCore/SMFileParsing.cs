using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SMFileParsingCore
{
    public class NodeAndModule
    {
        public int Node { get; set; }
        public string Module { get; set; }
    }

    public static class SMFileParsing
    {
        public static List<TouchActivityMessage> Parse(byte[] messageBytes, Dictionary<string, string> buttonConfig)
        {
            if (buttonConfig == null)
                buttonConfig = new Dictionary<string, string>();

            List<byte[]> messages = GetMessages(messageBytes);
            List<TouchActivityMessage> buttonTouches = new List<TouchActivityMessage>();
            foreach (byte[] message in messages)
            {
                TouchActivityMessage buttonPress = ParseMessage(message);

                if (buttonPress == null)
                {
                    continue;
                }
                string rCashButton = new RecyclerCashButtonFinder(buttonPress.MessageText, buttonConfig).Find();
                if (rCashButton == null)
                {
                    rCashButton = "";
                }
                // it is a recycler cash button
                buttonPress.RecyclerCashButton = rCashButton;
                buttonTouches.Add(buttonPress);
            }

            return buttonTouches;
        }

        private static TouchActivityMessage ParseMessage(byte[] message)
        {
            int nodeID = GetNodeID(message);
            string moduleName = GetModuleName(message);
            if (moduleName[moduleName.Length - 1] == 'က')
            {
                moduleName = moduleName.Substring(0, moduleName.Length - 1);
            }

            // Radiant v6 uses "TOUCH_ACTIVITY"
            // Radiant v15 uses "SMClient" (Station Manager Client)
            if (!moduleName.Contains("TOUCH_ACTIVITY") && !moduleName.Contains("SMClient"))
            {
                return null;
            }
            string messageText = GetMessageText(message);

            return new TouchActivityMessage
            {
                NodeID = nodeID,
                ModuleName = "TOUCH_ACTIVITY",
                MessageText = messageText
            };
        }

        public static List<NodeAndModule> GetNodesAndModules(byte[] bytes)
        {
            List<NodeAndModule> nodeAndModules = new List<NodeAndModule>();
            List<byte[]> messages = GetMessages(bytes);
            foreach (byte[] message in messages)
            {
                int nodeID = GetNodeID(message);
                string moduleName = GetModuleName(message);
                nodeAndModules.Add(new NodeAndModule { Node = nodeID, Module = moduleName });

            }
            return nodeAndModules;
        }

        private static int GetNodeID(byte[] message)
        {
            byte[] nodeIDBytes = message.Skip(20).Take(2).ToArray();
            string nodeIDStr = BitConverter.ToString(nodeIDBytes);
            string[] nodeIDBytesHex = nodeIDStr.Split('-');

            string nodeIDHex = nodeIDBytesHex[1] + nodeIDBytesHex[0];
            int nodeIDInt = -1;
            try
            {
                nodeIDInt = Convert.ToInt32(nodeIDHex, 16);
            }
            catch { }
            return nodeIDInt;
        }

        private static string GetModuleName(byte[] message)
        {
            int moduleNameIdx = 56;
            int msgTxtIdx = 96;
            byte[] moduleNameBytes = message.Skip(moduleNameIdx).Take(msgTxtIdx - moduleNameIdx)
                .ToArray();
            string moduleName = Encoding.Unicode.GetString(moduleNameBytes)
                .Replace("\0", string.Empty); // strips null characters from the string
            return moduleName;
        }

        private static string GetMessageText(byte[] message)
        {
            int msgTxtIdx = 96;
            byte[] messageTxtBytes = message.Skip(msgTxtIdx)
                .Take(message.Length - msgTxtIdx).ToArray();
            return Encoding.Unicode.GetString(messageTxtBytes)
                .Replace("\0", string.Empty);
        }

        public static List<byte[]> GetMessages(byte[] messageBytes)
        {
            try
            {
                int MESSAGE_LENGTH = 460;
                List<byte[]> messages = new List<byte[]>();

                int numMessages = messageBytes.Length / MESSAGE_LENGTH;

                for (int j = 0; j < numMessages; j++)
                {
                    byte[] thisMessage = messageBytes
                        .Skip(j * MESSAGE_LENGTH)
                        .Take(MESSAGE_LENGTH)
                        .ToArray();
                    messages.Add(thisMessage);
                }

                return messages;
            }
            catch (Exception ex)
            {
                return new List<byte[]>();
            }
        }
    }
}
