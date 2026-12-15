<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Rect_PrintUser.aspx.cs" Inherits="Rect_Print" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Ather - Prem Motors (Jaipur) Pvt. Ltd.</title>
    <link rel="icon" href="images/Ather_ico.png" />
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 0;
            padding: 20px;
            background-color: #f0f8ff; /* Light blue background for the screen */
        }

        .receipt-container {
            width: 800px; /* Standard width for a document */
            margin: 0 auto;
            padding: 40px;
            background-color: white;
            border: 1px solid #ccc;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            position: relative;
        }

        /* --- HEADER SECTION --- */
        .header {
            display: grid;
            grid-template-columns: 1fr 2fr 1fr; /* Defines three columns for a logo, central text, and right-side details */
            align-items: center; /* Vertically aligns all items in the grid */
            border-bottom: 2px solid #0056b3;
            padding-bottom: 1px;
            margin-bottom: 10px;
        }

        .header .left-section,
        .header .right-section,
        .header .center-section {
            display: flex;
            flex-direction: column;
            align-items: flex-start;
        }

        .header .center-section {
            align-items: center;
            text-align: center;
        }

        .header .right-section {
            align-items: flex-end;
            text-align: right;
        }

        .header .ather-logo {
            height: 80px;
            width: auto;
        }
        
        .header .prem-motors-logo {
            height: 150px;
            width: auto;
            margin-bottom: 5px;
        }

        .header h1 {
            margin: 0;
            font-size: 20px;
            color: #333;
        }

        .header .sub-heading {
            margin: 0;
            font-size: 14px;
            font-style: italic;
            color: #555;
        }

        .header .address {
            font-size: 12px;
            margin-top: 5px;
            line-height: 1.4;
        }

        .header .sales-service {
            font-size: 18px;
            font-weight: bold;
            text-align:center;
            margin-bottom: 5px;
            color: #0056b3;
        }

        .header .gst-cin {
            font-size: 11px;
            color: #666;
        }

        /* --- MAIN CONTENT SECTIONS --- */
        .section-title {
            font-size: 16px;
            font-weight: bold;
            background-color: #f2f2f2;
            padding: 5px 10px;
            margin-bottom: 10px;
            border-bottom: 1px solid #ccc;
            text-align: center;
        }
        
        .sub-section-title {
            font-size: 15px;
            font-weight: bold;
            margin-top: 20px;
            margin-bottom: 10px;
            color: #0056b3;
        }

        .details-grid {
            display: flex;
            justify-content: space-between;
           
            margin-bottom: 10px;
        }

        .details-column {
            /*flex: 1;*/
            display: flex;
            flex-direction: column;
            gap: 8px;
            margin-right:15px;
        }

        .detail-row {
            /*display: flex;*/
            align-items: baseline;
            font-size: 14px;
           
        }

        .detail-row label {
            font-weight: bold;
            flex-shrink: 0;
            white-space: nowrap;
            margin-right: 5px;
            width: 100px; /* Fixed width for labels */
        }
        
        /* Specific label widths for receipt details to align better */
        .receipt-details-column .detail-row label {
            width: 90px;
        }

        .form-field {
            /*flex-grow: 1;*/
            padding: 0 5px;
            min-width: 50px;
            background: none;
            border: none;
            outline: none;
            /*border-bottom: 1px dashed #333;*/
            font-size: 14px;
            color: #0000FF;
            text-transform:uppercase;
        }

        /* --- PAYMENT TABLE --- */
        .payment-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
        }

        .payment-table th, .payment-table td {
            border: 1px solid #000;
            padding: 8px;
            text-align: center;
            font-size: 14px;
        }

        .payment-table th {
            background-color: #f2f2f2;
        }

        .payment-table .form-field {
            border: none; /* Remove dashed border for fields within table cells */
            text-align: inherit; /* Align text within table cells naturally */
            padding: 0;
            margin: 0;
            height: 20px; /* Give some height to input fields in table */
            line-height: 20px;
            width: calc(100% - 10px); /* Adjust width for padding in cell */
        }
        
        .payment-table .form-field.amount {
            text-align: right;
        }

        /* --- FOOTER / SIGNATURE --- */
        .footer-text {
            font-size: 13px;
            text-align: center;
            margin-top: 30px;
            margin-bottom: 20px;
        }

        .signature-section {
            display: flex;
            justify-content: flex-end; /* Aligns to the right */
            margin-top: 10px;
            font-size: 14px;
        }

        .signature-field {
            text-align: center;
            width: 300px; /* Fixed width for signature area */
        }

        .signature-line {
            border-top: 1px solid #000;
            margin-bottom: 5px;
        }
        
        /* --- PRINT STYLES --- */
        @media print {
            body {
                background-color: white !important;
            }
            .receipt-container {
                box-shadow: none !important;
                border: none !important;
                width: 100% !important;
                padding: 0 !important;
            }
            input.form-field {
                border-bottom: 1px dashed #333;
            }
            .payment-table .form-field {
                border-bottom: none; /* Keep table inputs clean */
            }
            .payment-table .form-field.amount {
                text-align: right;
            }
        }
    </style>

    <script type="text/javascript">
        // Convert Number to Words (ALL CAPS)
        //function inWords(num) {
        //    const a = ["", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"];
        //    const b = ["", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"];
        //    if ((num = num.toString()).length > 9) return "OVERFLOW";
        //    let n = ("000000000" + num).substr(-9).match(/^(\d{2})(\d{2})(\d{2})(\d)(\d{2})$/);
        //    if (!n) return "";
        //    let str = "";
        //    str += (n[1] != 0) ? (a[Number(n[1])] || b[n[1][0]] + " " + a[n[1][1]]) + " CRORE " : "";
        //    str += (n[2] != 0) ? (a[Number(n[2])] || b[n[2][0]] + " " + a[n[2][1]]) + " LAKH " : "";
        //    str += (n[3] != 0) ? (a[Number(n[3])] || b[n[3][0]] + " " + a[n[3][1]]) + " THOUSAND " : "";
        //    str += (n[4] != 0) ? (a[Number(n[4])] || b[n[4][0]] + " " + a[n[4][1]]) + " HUNDRED " : "";
        //    str += (n[5] != 0) ? ((str != "") ? "AND " : "") + (a[Number(n[5])] || b[n[5][0]] + " " + a[n[5][1]]) + " ONLY" : "";
        //    return str.trim();
        //}

        // Auto update Amount in Words
        //document.getElementById("lblAmount").addEventListener("input", e=> {
        //    document.getElementById("amount_in_words").value = inWords(e.target.value);
        //});

        <%--  window.onload = function () {
        var lblAmount = document.getElementById("<%= lblAmount.ClientID %>");
        var lblWords = document.getElementById("<%= amount_in_words.ClientID %>");

        // Convert value from lblAmount
        var value = lblAmount.innerText || lblAmount.textContent;
        if (value && !isNaN(value)) {
             lblWords.innerText = inWords(value);
            //lblWords.innerText = inWords(lblAmount.innerText);
        }
    };--%>

<%--            function convertAmountToWords(value) {
        var lblWords = document.getElementById("<%= amount_in_words.ClientID %>");
        if (value && !isNaN(value)) {
            lblWords.innerText = inWords(value);
        } else {
            lblWords.innerText = "";
        }
    }--%>

    </script>

</head>
<body>
    <form id="form1" runat="server">
    <div class="receipt-container">
        <div class="header">
            <div class="left-section">
                <!-- Image of a simple Ather logo -->
                <img src="images/ather.png" alt="Ather Logo" class="ather-logo">
            </div>
            
            <div class="center-section">
                <h1>PREM MOTORS (JAIPUR) PVT. LTD.</h1>
                <%--<p class="sub-heading">(AUTHORISED ATHER DEALERSHIP)</p>--%>
                <asp:Label ID="lblLocAdd" runat="server" CssClass="address"></asp:Label>
                <%--<p class="address">Showroom & Workshop: E-101 Road No. 8, VKIA Area, Sikar Road, Jaipur Ph:- 0141-4411111 <br /> GST No.: 08A AICFP5655 J1ZQ CIN: U34201RJ2017PTC058149</p>--%>
                <p class="address">GST No.: 08AANCP5665J1ZQ CIN: U45401RJ2023PTC086149</p>
                 <u><p class="sales-service">CUSTOMER RECEIPTS</p></u>
            </div>

            <div class="right-section">
                <!-- Image of a simple Prem Motors logo -->
                <img src="images/premmotors.png" alt="Prem Motors Logo" class="prem-motors-logo">
            </div>
        </div>
        
        <div class="details-grid">
            <div class="details-column vehicle-customer-column">
                
                <div class="detail-row">
                    <label>Receipt No : </label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Label ID="lblRecNo" runat="server" CssClass="form-field"></asp:Label>
                </div>
                <div class="detail-row">
                    <label>Customer Id : </label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="lblcustId" runat="server" CssClass="form-field"></asp:Label>
                </div>
                <div class="detail-row">
                    <label>Customer Name : </label>
                    <asp:Label ID="lblCustName" runat="server"  CssClass="form-field"></asp:Label>
                </div>
                <div class="detail-row">
                    <label>Phone No : </label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="lblPhoneNo" runat="server" CssClass="form-field"></asp:Label>
                </div>
                <div class="detail-row">
                    <label>City : </label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="lblCity" runat="server" CssClass="form-field"></asp:Label>-
                    <asp:Label ID="lblPincode" runat="server" CssClass="form-field"></asp:Label>
                </div>
                <div class="detail-row">
                  <%--  <label>Remarks : </label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <div style="width:450px;"><asp:Label ID="lblRemarks" runat="server" CssClass="form-field"></asp:Label></div>--%>
                </div>
            </div>
            
            <div class="details-column receipt-details-column">
                
                <div class="detail-row">
                    <label>Receipt Date:</label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="lblRecDate" runat="server" CssClass="form-field"></asp:Label>
                    
                </div>
                <div class="detail-row">
                    <%--<label>Order Id:</label>
                    <input type="text" class="form-field" value=" ">
                    <asp:Label ID="lblOrderId" runat="server" CssClass="form-field"></asp:Label>--%>
                     <label>Invoice Number:</label>&nbsp;&nbsp;
                    <asp:Label ID="lblInvNo" runat="server" CssClass="form-field"></asp:Label>
                </div>
                <div class="detail-row">
                   <br />
                </div>
                <div class="detail-row">
                    <label>Customer GSTIN:</label>&nbsp;
                     <asp:Label ID="lblCustGSTIN" runat="server" CssClass="form-field"></asp:Label>
                </div>
                 <div class="detail-row">
                    <label>Sales Person:</label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     <asp:Label ID="lblSP" runat="server" CssClass="form-field"></asp:Label>
                </div>
            </div>
        </div>

          <div>
                 <fieldset>  
                    <legend style="font-family:Arial Black;color:navy;">Payment Details</legend>     
                    <table width="100%">
                        <tr style="text-align:left;">
                        <th>Payment Mode</th>
                        <th>Reference Number</th>
                       <%-- <th>Cheque Date</th>
                        <th>Drawer Bank</th>--%>
                        <th>Depositer Bank</th>
                        <th>Amount</th>
                        </tr>
                        <tr>
                            <td><asp:Label id="lblPayMode" runat="server" CssClass="form-field"></asp:Label></td>
                            <td><asp:Label id="lblTransNo" runat="server" CssClass="form-field"></asp:Label></td>
                            <%--<td><asp:Label id="lblChqDate" runat="server"></asp:Label></td>
                            <td><asp:Label id="lblDrawerBank" runat="server"></asp:Label></td>--%>
                            <td><asp:Label id="lblDepositerBank" runat="server" CssClass="form-field"></asp:Label></td>
                            <td><asp:Label id="lblAmount" runat="server" CssClass="form-field"></asp:Label></td>
                        </tr>
                    </table>
                 </fieldset>
            </div>

           <div><span>Remarks : </span><asp:Label ID="lblRemarks" runat="server" CssClass="form-field"></asp:Label></div>


        <div>
            <span>Amount in Words : </span>
            <asp:label ID="amount_in_words" runat="server" Enabled ="false" MaxLength="20" CssClass="form-field"></asp:label>
        </div>
   


        <div class="footer-text">
           
        <div class="signature-section">
            <div class="signature-field">
                 For PREM MOTORS (JAIPUR) PVT. LTD.<br /><br /><br />
                
                <p>Authorized Signatory</p>
            </div>
        </div>
 </div>

    </form>
</body>


</html>
