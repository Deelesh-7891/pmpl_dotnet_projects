using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;
using System.Drawing;
using TheMessages.Code;

namespace TheMessages
{
    public class PdfPCellProperties
    {
        public float FixedHeight { get; set; }
        public float BorderWidth { get; set; }
        public float BorderWidthRight { get; set; }
        public float BorderWidthBottom { get; set; }
        public bool UseAscender { get; set; }
        public bool UseDescender { get; set; }
        public float Padding { get; set; }

    }

    public class TopEntity : db_Entity
    {
        public decimal Payment { get; set; }
    }

    public class TopVendor
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalVatAmount { get; set; }
        public decimal TotalAmountWithVat { get; set; }
    }

    public class TopProduct
    {
        public int BillNumber { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalVatAmount { get; set; }
        public decimal TotalAmountWithVat { get; set; }
    }

    public class Common
    {
        public const string STATUS_PENDING = "Pending";
        public const string STATUS_CLOSE = "Close";
        public const string STATUS_CANCEL = "Cancel";
        public const string STATUS_COMPLETE = "Complete";
        public const string STATUS_PARTIAL = "Partial";
        public const string STATUS_DRAFT = "Draft";
        public const string STATUS_ALL = "All";
        public const string STATUS_NA = "N/A";
        public const string STATUS_NIL = "NIL";


        public const string STATUS_RECEIVED = "Received";
        public const string STATUS_BILLGENERATED = "Bill Generated";
        public const string STATUS_NOBILLES = "No Bills";
        public const string STATUS_CREATED = "Created";
        public const string STATUS_DELIVERED = "Delivered";
        public const string STATUS_BILLAMOUNT_RECEIVED = "Amount Received";

        public const string ENTITY_CLIENT = "client";
        public const string ENTITY_BRANCH = "branch";
        public const string ENTITY_FIRM = "firm";
        public const string ENTITY_SUPPLIER = "supplier";
        public const string ENTITY_OTHERS = "others";

        public class Action
        {
            public const string ACTION_DELIVERED_CHALLAN = "deliveredchallan";
            public const string ACTION_BILL_AMOUNTRECEIVED = "billAmountReceived";
            public const string ACTION_CHANGE_USER_PASSWORD = "changeuserpassword";
            public const string ACTION_CHANGE_MY_PASSWORD = "changemypassword";
            public const string ACTION_CHANGE_USER_EMAIL = "changeuseremail";
            public const string ACTION_CHANGE_MY_EMAIL = "changemyemail";
            public const string ACTION_CHANGE_PURCHASE_ORDER = "changepo";
        }

        public static Color GetStatusTextColor(string statusText)
        {
            Color color = Color.Black;
            switch (statusText.Trim())
            {
                case Common.STATUS_PENDING:
                    color = Color.Red;
                    break;
                case Common.STATUS_RECEIVED:
                case Common.STATUS_PARTIAL:
                    color = Color.Orange;
                    break;
                case Common.STATUS_BILLGENERATED:
                case Common.STATUS_CLOSE:
                    color = Color.Green;
                    break;
                case Common.STATUS_DRAFT:
                case Common.STATUS_COMPLETE:
                    color = Color.Blue;
                    break;
            }
            return color;
        }

        public static string AmountInWords(decimal amount)
        {
            int ONECRORE = 10000000;
            int ONELACK = 100000;
            int ONETHOUSAND = 1000;
            int ONEHUNDRED = 100;
            StringBuilder sb = new StringBuilder();
            //Million 1,000,000
            //Lack 1,00,000
            //Thousand 1,000
            //Hundred 100
            int intAmount = (int)amount;

            int crore = intAmount / ONECRORE;
            intAmount = intAmount % ONECRORE;

            if (crore > 0)
            {
                sb.AppendFormat("{0} Crore ", NumberToString(crore));
            }

            int lack = intAmount / ONELACK;
            intAmount = intAmount % ONELACK;

            if (lack > 0)
            {
                sb.AppendFormat("{0} Lack ", NumberToString(lack));
            }

            int thousand = intAmount / ONETHOUSAND;
            intAmount = intAmount % ONETHOUSAND;

            if (thousand > 0)
            {
                sb.AppendFormat("{0} Thousand ", NumberToString(thousand));
            }

            int hundred = intAmount / ONEHUNDRED;
            intAmount = intAmount % ONEHUNDRED;

            if (hundred > 0)
            {
                sb.AppendFormat("{0} Hundred ", NumberToString(hundred));
            }

            sb.AppendFormat("{0} Rupees And ", NumberToString(intAmount));

            string strAmount = amount.ToString();
            int decAmount = Convert.ToInt32(strAmount.Substring(strAmount.IndexOf(".") + 1));
            if (decAmount > 0)
            {
                //sb.AppendFormat("{0} Paisa ", NumberToString(decAmount));
                sb.Append("Zero Paisa ");
            }
            else
            {
                sb.Append("Zero Paisa ");
            }
            return sb.ToString();
        }

        private static string NumberToString(int number)
        {
            if (number > 19)
            {
                string strNumber = string.Empty;
                int tens = number / 10;
                strNumber = Tens(tens);
                number = number % 10;
                strNumber += " " + OneToNinteen(number);
                return strNumber;
            }
            else
            {
                return OneToNinteen(number);
            }
        }

        private static string OneToNinteen(int number)
        {
            string strNumber = string.Empty;
            switch (number)
            {
                case 1: strNumber = "One"; break;
                case 2: strNumber = "Two"; break;
                case 3: strNumber = "Three"; break;
                case 4: strNumber = "Four"; break;
                case 5: strNumber = "Five"; break;
                case 6: strNumber = "Six"; break;
                case 7: strNumber = "Seven"; break;
                case 8: strNumber = "Eight"; break;
                case 9: strNumber = "Nine"; break;
                case 10: strNumber = "Ten"; break;
                case 11: strNumber = "Eleven"; break;
                case 12: strNumber = "Twelve"; break;
                case 13: strNumber = "Thirteen"; break;
                case 14: strNumber = "Fourteen"; break;
                case 15: strNumber = "Fifteen"; break;
                case 16: strNumber = "Sixteen"; break;
                case 17: strNumber = "Seventeen"; break;
                case 18: strNumber = "Eighteen"; break;
                case 19: strNumber = "Ninteen"; break;
            }
            return strNumber;
        }

        private static string Tens(int number)
        {
            string strNumber = string.Empty;
            switch (number)
            {
                case 2: strNumber = "Twenty"; break;
                case 3: strNumber = "Thirty"; break;
                case 4: strNumber = "Forty"; break;
                case 5: strNumber = "Fifty"; break;
                case 6: strNumber = "Sixty"; break;
                case 7: strNumber = "Seventy"; break;
                case 8: strNumber = "Eighty"; break;
                case 9: strNumber = "Ninty"; break;
            }
            return strNumber;
        }

    }
}