using System.CodeDom;
using System.Collections.Generic;
using System.Linq;

namespace SMFileParsingCore
{
    public static class RecyclerCashButtons
    {
        public const string RECYCLER_CASH_TENDER = "RECYCLER_CASH_TENDER";
        public const string CASH_DYNAMIC_5 = "CASH_DYNAMIC_5";
        public const string CASH_DYNAMIC_10 = "CASH_DYNAMIC_10";
        public const string CASH_DYNAMIC_20 = "CASH_DYNAMIC_20";
        public const string CASH_DYNAMIC_50 = "CASH_DYNAMIC_50";
        public const string CASH_DYNAMIC_100 = "CASH_DYNAMIC_100";
        public const string CASH_DYNAMIC_NEXT = "CASH_DYNAMIC_NEXT";
        public const string CASH_DYNAMIC_EXACT = "CASH_DYNAMIC_EXACT";
        public const string CASH_ENTER = "CASH_ENTER";
        public const string CASH_CANCEL = "CASH_CANCEL";
        public const string CASH_KEY_1 = "CASH_KEY_1";
        public const string CASH_KEY_2 = "CASH_KEY_2";
        public const string CASH_KEY_3 = "CASH_KEY_3";
        public const string CASH_KEY_4 = "CASH_KEY_4";
        public const string CASH_KEY_5 = "CASH_KEY_5";
        public const string CASH_KEY_6 = "CASH_KEY_6";
        public const string CASH_KEY_7 = "CASH_KEY_7";
        public const string CASH_KEY_8 = "CASH_KEY_8";
        public const string CASH_KEY_9 = "CASH_KEY_9";
        public const string CASH_KEY_0 = "CASH_KEY_0";
        public const string CASH_KEY_00 = "CASH_KEY_00";
        public const string CASH_KEY_CLEAR = "CASH_KEY_CLEAR";
        public const string END_SHIFT = "END_SHIFT";
        public const string END_DAY = "END_DAY";
        public const string CHECK_TENDER = "CHECK_TENDER";
        public const string REFUND = "REFUND";
        public const string YES = "YES";
        public const string NO = "NO";
        public const string REASONCODE_CANCEL = "REASONCODE_CANCEL";
        public const string REASONCODE_UP = "REASONCODE_UP";
        public const string REASONCODE_DOWN = "REASONCODE_DOWN";
        public const string CASH_TENDER = "CASH_TENDER";
        public const string WAIT_ON_RECYCLER = "WAIT_ON_RECYCLER";
        public const string FUEL_PREPAY_REFUND = "FUEL_PREPAY_REFUND";
        public const string PAY_OUT = "PAY_OUT";
        public const string GO_BACK = "GO_BACK";
        public const string SAFE_DROP = "SAFE_DROP";
    }

    public static class RecyclerCashMessages
    {
        public const string RECYCLER_CASH_TENDER = "tdr_split_2";
        public const string CASH_DYNAMIC_5 = "\"Tdr_5Dollar";
        public const string CASH_DYNAMIC_10 = "\"Tdr_10Dollar";
        public const string CASH_DYNAMIC_20 = "\"Tdr_20Dollar";
        public const string CASH_DYNAMIC_50 = "\"tdr_50dollar";
        public const string CASH_DYNAMIC_100 = "\"tdr_100dollar";
        public const string CASH_DYNAMIC_NEXT = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Dynamic4\", bitmap: \"Tdr_NextDollar";
        public const string CASH_DYNAMIC_EXACT = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Dynamic5\", bitmap: \"tdr_exctdollar";
        public const string CASH_DYNAMIC_ENTER = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Enter\", bitmap: \"Tdr_Enter";
        public const string CASH_DYNAMIC_CANCEL = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Go_Back\", bitmap: \"sys_goback";
        public const string CASH_KEY_1 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_1\", bitmap: \"Num_01";
        public const string CASH_KEY_2 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_2\", bitmap: \"Num_02";
        public const string CASH_KEY_3 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_3\", bitmap: \"Num_03";
        public const string CASH_KEY_4 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_4\", bitmap: \"Num_04";
        public const string CASH_KEY_5 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_5\", bitmap: \"Num_05";
        public const string CASH_KEY_6 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_6\", bitmap: \"Num_06";
        public const string CASH_KEY_7 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_7\", bitmap: \"Num_07";
        public const string CASH_KEY_8 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_8\", bitmap: \"Num_08";
        public const string CASH_KEY_9 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_9\", bitmap: \"Num_09";
        public const string CASH_KEY_0 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_0\", bitmap: \"num_0";
        public const string CASH_KEY_00 = "Button Press - frame: \"Tender Dynamic Get A\"(4294968539), name: \"Key_00\", bitmap: \"num_00";
        public const string CASH_KEY_CLEAR = "num_clear";
        public const string END_SHIFT = "fn_endshift";
        public const string END_DAY = "fn_endday";
        public const string CHECK_TENDER = "tdr_check";
        public const string REFUND = "fn_refund";
        public const string YES = "Button Press - frame: \"Common Yes/No\"(4294968508), name: \"Yes\", bitmap: \"sys_yes";
        public const string NO = "Button Press - frame: \"Common Yes/No\"(4294968508), name: \"No\", bitmap: \"sys_no";
        public const string REASONCODE_CANCEL = "Button Press - frame: \"Other Reason Codes\"(4294968484), name: \"Cancel\", bitmap: \"sys_goback";
        public const string REASONCODE_UP = "Button Press - frame: \"Other Reason Codes\"(4294968484), name: \"Up Arrow\", bitmap: \"Sys_ScrollUp";
        public const string REASONCODE_DOWN = "Button Press - frame: \"Other Reason Codes\"(4294968484), name: \"Down Arrow\", bitmap: \"Sys_ScrollDown";
        public const string CASH_TENDER = "tdr_cash_drawer";
        public const string CASH_TENDER_V15 = "tdr_cash.png";
        public const string WAIT_ON_RECYCLER = "tdr_full_2";
        public const string FUEL_PREPAY_REFUND = "Button Press - frame: \"Fuel Control\"(4294968429), name: \"Pay";
        public const string PAY_OUT = "fn_payout";
        public const string GO_BACK = "name: \"Cancel\", bitmap: \"sys_goback";
        public const string SAFE_DROP = "fn_safedrop";
        public const string SAFE_DROP_V15 = "tdr_safe_drop";
    }

    public class RecyclerCashButtonFinder
    {
        private readonly List<KeyValuePair<string, string>> _mapping = new List<KeyValuePair<string, string>>
        {
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_TENDER, RecyclerCashMessages.CASH_TENDER),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_TENDER, RecyclerCashMessages.CASH_TENDER_V15),
            new KeyValuePair<string, string>(RecyclerCashButtons.RECYCLER_CASH_TENDER, RecyclerCashMessages.RECYCLER_CASH_TENDER),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_5, RecyclerCashMessages.CASH_DYNAMIC_5),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_10, RecyclerCashMessages.CASH_DYNAMIC_10),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_20, RecyclerCashMessages.CASH_DYNAMIC_20),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_50, RecyclerCashMessages.CASH_DYNAMIC_50),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_100, RecyclerCashMessages.CASH_DYNAMIC_100),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_NEXT, RecyclerCashMessages.CASH_DYNAMIC_NEXT),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_DYNAMIC_EXACT, RecyclerCashMessages.CASH_DYNAMIC_EXACT),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_ENTER, RecyclerCashMessages.CASH_DYNAMIC_ENTER),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_CANCEL, RecyclerCashMessages.CASH_DYNAMIC_CANCEL),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_1, RecyclerCashMessages.CASH_KEY_1),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_2, RecyclerCashMessages.CASH_KEY_2),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_3, RecyclerCashMessages.CASH_KEY_3),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_4, RecyclerCashMessages.CASH_KEY_4),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_5, RecyclerCashMessages.CASH_KEY_5),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_6, RecyclerCashMessages.CASH_KEY_6),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_7, RecyclerCashMessages.CASH_KEY_7),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_8, RecyclerCashMessages.CASH_KEY_8),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_9, RecyclerCashMessages.CASH_KEY_9),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_0, RecyclerCashMessages.CASH_KEY_0),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_00, RecyclerCashMessages.CASH_KEY_00),
            new KeyValuePair<string, string>(RecyclerCashButtons.CASH_KEY_CLEAR, RecyclerCashMessages.CASH_KEY_CLEAR),
            new KeyValuePair<string, string>(RecyclerCashButtons.END_SHIFT, RecyclerCashMessages.END_SHIFT),
            new KeyValuePair<string, string>(RecyclerCashButtons.END_DAY, RecyclerCashMessages.END_DAY),
            new KeyValuePair<string, string>(RecyclerCashButtons.CHECK_TENDER, RecyclerCashMessages.CHECK_TENDER),
            new KeyValuePair<string, string>(RecyclerCashButtons.REFUND, RecyclerCashMessages.REFUND),
            new KeyValuePair<string, string>(RecyclerCashButtons.YES, RecyclerCashMessages.YES),
            new KeyValuePair<string, string>(RecyclerCashButtons.NO, RecyclerCashMessages.NO),
            new KeyValuePair<string, string>(RecyclerCashButtons.REASONCODE_CANCEL, RecyclerCashMessages.REASONCODE_CANCEL),
            new KeyValuePair<string, string>(RecyclerCashButtons.REASONCODE_UP, RecyclerCashMessages.REASONCODE_UP),
            new KeyValuePair<string, string>(RecyclerCashButtons.REASONCODE_DOWN, RecyclerCashMessages.REASONCODE_DOWN),
            new KeyValuePair<string, string>(RecyclerCashButtons.WAIT_ON_RECYCLER, RecyclerCashMessages.WAIT_ON_RECYCLER),
            new KeyValuePair<string, string>(RecyclerCashButtons.FUEL_PREPAY_REFUND, RecyclerCashMessages.FUEL_PREPAY_REFUND),
            new KeyValuePair<string, string>(RecyclerCashButtons.PAY_OUT, RecyclerCashMessages.PAY_OUT),
            new KeyValuePair<string, string>(RecyclerCashButtons.GO_BACK, RecyclerCashMessages.GO_BACK),
            new KeyValuePair<string, string>(RecyclerCashButtons.SAFE_DROP, RecyclerCashMessages.SAFE_DROP),
            new KeyValuePair<string, string>(RecyclerCashButtons.SAFE_DROP, RecyclerCashMessages.SAFE_DROP_V15)
        };
        private Dictionary<string, string> _userMapping;
        public string MessageText { get; set; }

        public RecyclerCashButtonFinder(string msg)
        {
            MessageText = msg;
            _userMapping = new Dictionary<string, string>();
        }

        public RecyclerCashButtonFinder(string msg, Dictionary<string, string> bc)
        {
            MessageText = msg;
            _userMapping = bc;
        }

        /// <summary>
        /// Find the Recycler Cash Button Key from current message text.
        /// </summary>
        /// <returns>String representing the button or null if not a recycler cash button</returns>
        public string Find()
        {
            bool foundIt = false;
            string answer = "";
            foreach (var mapping in _mapping)
            {
                string key = mapping.Key;
                string searchText = mapping.Value;

                if (MessageText.Contains(searchText))
                {
                    foundIt = true;
                    answer = key;
                    break;
                }
            }
            if (foundIt)
            {
                return answer;
            }

            if (_userMapping == null || _userMapping.Count == 0)
                return null;

            answer = "";
            for (int j = 0; j < _userMapping.Count; j++)
            {
                string key = _userMapping.ElementAt(j).Key;
                string searchText = _userMapping.ElementAt(j).Value;

                if (MessageText.Contains(searchText))
                {
                    foundIt = true;
                    answer = key;
                    break;
                }
            }
            return foundIt ? answer : null;
        }
    }
}
