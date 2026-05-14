using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMFileParsingCore
{
    /// <summary>
    /// Object parsed from a log file line informing us of touch activity
    /// </summary>
    public class TouchActivityMessage
    {
        /// <summary>
        /// Identifies which POS terminal the activity happened on
        /// </summary>
        public int NodeID { get; set; }
        /// <summary>
        /// Should always be TOUCH_ACTIVITY
        /// </summary>
        public string ModuleName { get; set; }
        /// <summary>
        /// Contains text identifying the button
        /// </summary>
        public string MessageText { get; set; }
        public string RecyclerCashButton { get; set; }

        /// <summary>
        /// Organize a list of messages by terminal ID.
        /// </summary>
        /// <param name="messages">List of touch messages</param>
        /// <returns>Dictionary mapping Node IDs to message lists</returns>
        public static Dictionary<int, List<TouchActivityMessage>> 
            OrganizeByNode(List<TouchActivityMessage> messages)
        {
            Dictionary<int, List<TouchActivityMessage>> messagesOrganized = 
                new Dictionary<int, List<TouchActivityMessage>>();
            List<int> nodeIDs = messages.Select(m => m.NodeID).Distinct().ToList();

            foreach (int nodeID in nodeIDs)
            {
                List<TouchActivityMessage> messagesForThisNode =
                    messages.Where(m => m.NodeID == nodeID).ToList();
                messagesOrganized.Add(nodeID, messagesForThisNode);
            }

            return messagesOrganized;
        }
    }
}
