<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customer_Receipts.aspx.cs" Inherits="Customer_Receipts" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ather - Prem Motors (Jaipur) Pvt. Ltd.</title>
    <link href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>

    <link rel="icon" href="images/Ather_ico.png" />
      <style>
        body {font-family: Arial, sans-serif; background:#f4f4f4;}
        .container {max-width:950px;margin:20px auto;padding:20px;background:#fff;box-shadow:0 0 10px rgba(0,0,0,0.2);}
        header {display:flex;justify-content:space-between;align-items:center;border-bottom:2px solid #0056b3;padding-bottom:1px;margin-bottom:1px;}
        header h1 {margin:0;color:#0056b3;}
        .btn-switch {background:#007bff;color:#fff;border:none;padding:8px 15px;margin-left:5px;cursor:pointer;border-radius:5px;}
        .btn-switch:hover {background:#0056b3;}
        .form-section {border:1px solid #ccc;margin-bottom:8px;padding:15px;background:#f9f9f9;}
        .form-section-title {background:#0056b3;color:#fff;padding:8px;font-weight:bold;}
        .form-row {display:flex;flex-wrap:wrap;margin-bottom:10px;}
        .form-field {flex:1;display:flex;align-items:center;margin-right:20px;}
        .form-field label {width:150px;font-size:14px;}
        .form-field input, .form-field textarea, .form-field select {
          flex:1;padding:8px;background:#e6e6e6;border:1px solid #ccc;border-radius:3px;
          text-transform:uppercase;
     }
    .form-field textarea {resize:vertical;min-height:50px;}
    .submit-btn {background:#0056b3;color:#fff;padding:10px 20px;border:none;border-radius:5px;cursor:pointer;}
    .mandatory-star {color:red;font-weight:bold;margin-left:4px;}
    .hidden {display:none;}
  </style>
</head>
<body>


    <form id="form1" runat="server">
        
    <%--<script type="text/javascript">
     $(function () {
         $("#<%=dd_cheque_date.ClientID %>").datepicker();
     });
    </script>--%>

        <div style="text-align:right; background-color:navy; color:white; border-bottom:1px solid #000;">
                <span>Welcome!&nbsp;<%= Session["recname"]%></span>&nbsp;<a style="color:red;" href="SignIn.aspx?logout=logout">Logout</a></div>
    <div class="container">
        
  <header>
      <img src="images/ather.png" alt="Prem Motors" height="50" />
      <h1>Ather - Prem Motors (Jaipur) Pvt. Ltd.</h1>
  <div><img src="images/premmotors.png" width="100px" alt="Prem Motors" /></div>
  </header>
   
  <%--<form id="dataForm" onsubmit="submitForm(event)">--%>
<div class="form-section">
    <asp:RadioButton ID="rdpSale" runat="server" Text="SALE" GroupName="WorkType" AutoPostBack="True" OnCheckedChanged="rdpSale_CheckedChanged" OnClientClick="togglePaymentFields()"/>
    &nbsp;&nbsp;&nbsp;&nbsp;
    <asp:RadioButton ID="rdpService" runat="server" Text="SERVICE" GroupName="WorkType" AutoPostBack="True" OnClientClick="togglePaymentFields()" OnCheckedChanged="rdpService_CheckedChanged" />
    &nbsp;&nbsp;&nbsp;&nbsp;
    <asp:RadioButton ID="rdpIns" runat="server" Text="INSURANCE" GroupName="WorkType" AutoPostBack="True" OnClientClick="togglePaymentFields()" OnCheckedChanged="rdpIns_CheckedChanged"/>
</div>
    
    <!-- RECEIPT DETAILS -->
    <div class="form-section">
          <div style="float:right;">
          <%--<button type="button" class="btn-switch" onclick="switchForm('sales')">Sales</button>
          <button type="button" class="btn-switch" onclick="switchForm('service')">Service</button>--%>
          <button type="button" TabIndex="20" class="btn-switch" onclick="window.location.href='CustRect_Details.aspx'">View</button>
    </div>
      <div class="form-section-title">RECEIPT DETAILS</div>
      <div class="form-row">
        <div class="form-field">
          <label>Receipt No</label>
          <%--<input type="text" id="receiptNo" name="receipt_no" readonly>--%>
            <asp:TextBox ID="receiptNo" runat="server" Enabled="false" MaxLength="20" placeholder="Receipt No" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="form-field">
          <label>Receipt Date</label>
            <asp:TextBox ID="receipt_date" runat="server" Enabled="false" MaxLength="20" placeholder="Receipt No" CssClass="form-control"></asp:TextBox>
          <%--<input type="date" id="receipt_date" name="receipt_date" readonly>--%>
        </div>
      </div>
      <div class="form-row">
        <div class="form-field">
          <asp:Label ID="lblOrder" runat="server" Text="Order Id"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
         <%-- <asp:label id="labelOrder" runat="server" Text="Order Id"></asp:label>--%>
            <asp:TextBox ID="order_id" runat="server" Visible ="true" TabIndex="1" MaxLength="10" oninput="autoCopySales()" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="Req1" runat="server" ControlToValidate ="order_id" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
            <asp:TextBox ID="VINNo" runat="server" Visible ="false" MaxLength="7" TabIndex="1" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate ="VINNo" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
           
        </div>
        <div class="form-field">
          <asp:Label ID="lblCustId" runat="server" Text="Order Id"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
          <%--<label id="labelCustomer">Customer Id</label>--%>
          <asp:TextBox ID="customer_id" runat="server" Visible ="true" MaxLength="20" TabIndex="2" CssClass="form-control"></asp:TextBox>

          <asp:TextBox ID="VehNo" runat="server" Visible ="false" MaxLength="12" TabIndex="2" CssClass="form-control"></asp:TextBox>
          <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate ="VehNo" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
          
        </div>
      </div>
      <div class="form-row">
        <div class="form-field">
          <label>Customer Name</label>
            <asp:TextBox ID="customer_name" runat="server" TabIndex="3" MaxLength="150" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="Req2" runat="server" ControlToValidate ="customer_name" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
        </div>
        <div class="form-field">
            <label>GST No</label>
            <asp:TextBox ID="gst_no" runat="server" TabIndex="4" MaxLength="15" CssClass="form-control"></asp:TextBox>
        </div>
      </div>
      <div class="form-row">
        <div class="form-field">
          <label>PAN No</label>
          <asp:TextBox ID="pan_no" runat="server" TabIndex="5" MaxLength="10" CssClass="form-control"></asp:TextBox>
        </div>
        <div class="form-field">
          <label>Phone No</label>
          <asp:TextBox ID="phone_no" runat="server" TabIndex="6" MaxLength="10" CssClass="form-control"></asp:TextBox>
          <asp:RequiredFieldValidator ID="req3" runat="server" ControlToValidate ="phone_no" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ID="req24" runat="server" ControlToValidate="phone_no"  
                            Display="Dynamic" ForeColor="Red" ErrorMessage="Invalid Mobile No" ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
        </div>
      </div>
      <div class="form-row">
        <div class="form-field full-width">
          <label>Address</label>
           <asp:TextBox ID="address1" runat="server" TabIndex="7" TextMode="MultiLine" MaxLength="20" CssClass="form-control"></asp:TextBox>
             <asp:RequiredFieldValidator ID="req4" runat="server" ControlToValidate ="address1" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
        </div>
      </div>
      <div class="form-row">
        <div class="form-field">
          <label>City</label>
            <asp:TextBox ID="city" runat="server" TabIndex="8" MaxLength="20" CssClass="form-control"></asp:TextBox>
             <asp:RequiredFieldValidator ID="req5" runat="server" ControlToValidate ="city" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
        </div>
        <div class="form-field">
          <label>State</label>
            <%--<asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control"></asp:DropDownList>--%>
            <asp:TextBox ID="state" runat="server" TabIndex="9" MaxLength="20" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="req6" runat="server" ControlToValidate ="state" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
        </div>
      </div>
      <div class="form-row">
        <div class="form-field">
          <label>Pincode </label>
            <asp:TextBox ID="pin_code_no" runat="server" TabIndex="10" MaxLength="6" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="req7" runat="server" ControlToValidate ="pin_code_no" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="pin_code_no"  
                            Display="Dynamic" ForeColor="Red" ErrorMessage="Only Number" ValidationExpression="^[0-9]{6}$"></asp:RegularExpressionValidator>
        </div>
        <div class="form-field">
            <label>Chassis No</label>
            <asp:TextBox ID="chassis_no" runat="server" TabIndex="11" MaxLength="20" CssClass="form-control"></asp:TextBox>
        </div>
      </div>
        <div class="form-row">
        <div class="form-field">
          <label>Model</label>
             <asp:DropDownList ID="DrpModel" runat="server" CssClass="form-control"></asp:DropDownList><asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate ="DrpModel" ErrorMessage="*" InitialValue="Select Model" ForeColor="Red"></asp:RequiredFieldValidator>
        </div>
        <div class="form-field">
          <label>Invoice No</label>
            <asp:TextBox ID="txtInvNo" runat="server" TabIndex="11" MaxLength="20" CssClass="form-control"></asp:TextBox>
        </div>
      </div>

        <div class="form-row">
            <div class="form-field">
                 <div>Sales Person</div>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <asp:DropDownList ID="DrpSalesPerson" runat="server" CssClass="form-control"></asp:DropDownList>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate ="DrpSalesPerson" ErrorMessage="*" InitialValue="Select Sales Person" ForeColor="Red"></asp:RequiredFieldValidator>
                </div>
            </div>

      <div class="form-row">
      <div class="form-field full-width">
          <label>Remarks</label>
            <asp:TextBox ID="remarks" runat="server" TabIndex="12" TextMode ="MultiLine" MaxLength="20" CssClass="form-control"></asp:TextBox>
      </div>
      </div>
    </div>


    <!-- PAYMENT DETAILS -->
    <div class="form-section">
      <div class="form-section-title">PAYMENT DETAILS</div>
      
      <div class="form-row">
        <div class="form-field">
          <label>Payment Mode</label>
          <select id="payMode" runat="server" name="pay_mode" onchange="togglePaymentFields()">
              
            <option value="">SELECT MODE</option>
            <option value="CASH">CASH</option>
            <option value="CHEQUE">CHEQUE</option>
            <option value="CARD">CREDIT / DEBIT CARD</option>
            <option value="UPI">IMPS</option>
            <option value="UPI">UPI / QR CODE</option>
            <option value="RTGS">RTGS / NEFT</option>
          </select>
        </div>
      </div>

      <!-- ALL FIELDS (controlled by JS) -->
      <div class="form-row" id="bankNameRow">
        <div class="form-field">
          <label>Bank Name</label>
            <asp:TextBox ID="bank_name" runat="server" MaxLength="20" CssClass="form-control"></asp:TextBox>
        </div>
      </div>
      <div class="form-row" id="utrNoRow">
        <div class="form-field">
          <label>UTR/TID/Ref. No</label>
            <asp:TextBox ID="utr_no" runat="server" MaxLength="20" CssClass="form-control"></asp:TextBox>
            <asp:RegularExpressionValidator
                ID="rev_utr_no"
                runat="server"
                ControlToValidate="utr_no"
                ValidationExpression="^.{6,20}$"
                ErrorMessage="UTR Number must be between 6 and 20 characters."
                ForeColor="Red"
                Display="Dynamic">
            </asp:RegularExpressionValidator>
        </div>
      </div>

       <%-- <div class="form-row" id="tidNoRow">
        <div class="form-field">
          <label>TID No</label>
            <asp:TextBox ID="tid_no" runat="server"  MaxLength="20" CssClass="form-control"></asp:TextBox>
        </div>
      </div>--%>

      <div class="form-row" id="depositBankRow">
        <div class="form-field">
          <label>Bank Card</label>
            <asp:DropDownList ID="deposit_bank" runat="server" CssClass="form-control"></asp:DropDownList>
          <%--  <asp:TextBox ID="deposit_bank" runat="server"  MaxLength="20" CssClass="form-control"></asp:TextBox>--%>
          
        </div>
      </div>

      <div class="form-row" id="drawerBankRow">
        <div class="form-field">
          <label>Drawer Bank</label>
            <asp:DropDownList ID="drawer_bank" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
      </div>

      <div class="form-row" id="ddChequeRow">
        <div class="form-field">
          <label>DD/Cheque No</label>
            <asp:TextBox ID="dd_cheque_no" runat="server" MaxLength="20" CssClass="form-control"></asp:TextBox>
         
        </div>
        <div class="form-field">
          <label>DD/Cheque Date</label>
            <asp:TextBox ID="dd_cheque_date" runat="server" MaxLength="20" placeholder="yyyy-mm-dd" CssClass="form-control"></asp:TextBox>
         
        </div>
      </div>
      <div class="form-row" id="creditCardRow">
        <div class="form-field">
          <label>Credit Card No</label>
            <asp:TextBox ID="credit_card_no" runat="server" MaxLength="20" CssClass="form-control"></asp:TextBox>
        </div>
      </div>
      <div class="form-row" id="receiptAmountRow">
        <div class="form-field">
          <label>Receipt Amount</label>
            <asp:TextBox ID="receipt_amount" runat="server" MaxLength="8" CssClass="form-control"></asp:TextBox>
            <asp:RequiredFieldValidator ID="req8" runat="server" ControlToValidate ="receipt_amount" ErrorMessage="*" ForeColor="Red"></asp:RequiredFieldValidator>
               <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server"
                             ControlToValidate="receipt_amount" Display="Dynamic" 
                             ErrorMessage="Only numeric" ForeColor="Red" ValidationExpression="^[0-9]*$" ValidationGroup="CustName">
                      </asp:RegularExpressionValidator>--%>

             <asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server"
                             ControlToValidate="receipt_amount" Display="Dynamic" 
                             ErrorMessage="Only numeric" ForeColor="Red" ValidationExpression="^\d+(\.\d{1,2})?$" ValidationGroup="CustName">
                      </asp:RegularExpressionValidator>
        </div>
      </div>
      <div class="form-row" id="amountWordsRow">
        <div class="form-field full-width">
          <label>Amount in Words</label>
            <asp:TextBox ID="amount_in_words" runat="server" Enabled ="false" MaxLength="20" CssClass="form-control"></asp:TextBox>
        </div>
      </div>
    </div>
        <div style="text-align:center;">
        <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="submit-btn" OnClick="btnSubmit_Click"  />
        <asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Reset" class="submit-btn" OnClick="btnCancel_Click" />
        </div>
  <%--</form>--%>
</div>

<script>
let salesCounter=1, serviceCounter=1, currentForm="sales";

// Switch between Sales/Service
function switchForm(type){
  currentForm=type;
  document.getElementById("receipt_date").value=getToday();
  if(type==="sales"){
    //document.getElementById("labelOrder").textContent="Order ID";
    //document.getElementById("labelCustomer").textContent="Customer ID";
      document.getElementById("order_id").setAttribute("oninput", "autoCopySales()");
    //document.getElementById("receiptNo").value="REC250000"+String(salesCounter).padStart(2,'0');
  }else{
    //document.getElementById("labelOrder").textContent="VIN No";
   // document.getElementById("labelCustomer").textContent="Vehicle No";
    document.getElementById("order_id").removeAttribute("oninput");
    //document.getElementById("receiptNo").value="RCP250000"+String(serviceCounter).padStart(2,'0');
  }
}

// Today’s Date
function getToday(){
  const d=new Date();
  return d.toISOString().slice(0,10);
}

// Auto copy for Sales
function autoCopySales(){
  if(currentForm==="sales"){
    document.getElementById("customer_id").value=document.getElementById("order_id").value;
  }
}

// Convert Number to Words (ALL CAPS)
//function inWords(num){
//  const a=["","ONE","TWO","THREE","FOUR","FIVE","SIX","SEVEN","EIGHT","NINE","TEN","ELEVEN","TWELVE","THIRTEEN","FOURTEEN","FIFTEEN","SIXTEEN","SEVENTEEN","EIGHTEEN","NINETEEN"];
//  const b=["","","TWENTY","THIRTY","FORTY","FIFTY","SIXTY","SEVENTY","EIGHTY","NINETY"];
//  if((num=num.toString()).length>9) return "OVERFLOW";
//  let n=("000000000"+num).substr(-9).match(/^(\d{2})(\d{2})(\d{2})(\d)(\d{2})$/);
//  if(!n) return "";
//  let str="";
//  str+=(n[1]!=0)?(a[Number(n[1])]||b[n[1][0]]+" "+a[n[1][1]])+" CRORE ":"";
//  str+=(n[2]!=0)?(a[Number(n[2])]||b[n[2][0]]+" "+a[n[2][1]])+" LAKH ":"";
//  str+=(n[3]!=0)?(a[Number(n[3])]||b[n[3][0]]+" "+a[n[3][1]])+" THOUSAND ":"";
//  str+=(n[4]!=0)?(a[Number(n[4])]||b[n[4][0]]+" "+a[n[4][1]])+" HUNDRED ":"";
//  str+=(n[5]!=0)?((str!="")?"AND ":"")+(a[Number(n[5])]||b[n[5][0]]+" "+a[n[5][1]])+" ONLY":"";
//  return str.trim();
    //}

    //with paisa handling

function inWords(num) {
    const a = ["", "ONE", "TWO", "THREE", "FOUR", "FIVE", "SIX", "SEVEN", "EIGHT", "NINE", "TEN", "ELEVEN", "TWELVE", "THIRTEEN", "FOURTEEN", "FIFTEEN", "SIXTEEN", "SEVENTEEN", "EIGHTEEN", "NINETEEN"];
    const b = ["", "", "TWENTY", "THIRTY", "FORTY", "FIFTY", "SIXTY", "SEVENTY", "EIGHTY", "NINETY"];

    if (isNaN(num)) return "INVALID INPUT";

    // Split number into rupees and paise
    let [rupees, paise] = num.toString().split(".");
    paise = paise ? paise.substring(0, 2).padEnd(2, "0") : "00"; // handle 1-digit decimals as 10s (e.g., .5 = 50)

    if (rupees.length > 9) return "OVERFLOW";
    let n = ("000000000" + rupees).substr(-9).match(/^(\d{2})(\d{2})(\d{2})(\d)(\d{2})$/);
    if (!n) return "";

    let str = "";
    str += (n[1] != 0) ? (a[Number(n[1])] || b[n[1][0]] + " " + a[n[1][1]]) + " CRORE " : "";
    str += (n[2] != 0) ? (a[Number(n[2])] || b[n[2][0]] + " " + a[n[2][1]]) + " LAKH " : "";
    str += (n[3] != 0) ? (a[Number(n[3])] || b[n[3][0]] + " " + a[n[3][1]]) + " THOUSAND " : "";
    str += (n[4] != 0) ? (a[Number(n[4])] || b[n[4][0]] + " " + a[n[4][1]]) + " HUNDRED " : "";
    str += (n[5] != 0) ? ((str != "") ? "AND " : "") + (a[Number(n[5])] || b[n[5][0]] + " " + a[n[5][1]]) : "";

    str = str.trim();
    let finalStr = "";

    if (paise === "00") {
        finalStr = str + " RUPEES ONLY";
    } else {
        // Convert paise separately (up to 99)
        let p = parseInt(paise);
        let paiseStr = "";
        if (p > 0) {
            if (p < 20) paiseStr = a[p];
            else paiseStr = b[Math.floor(p / 10)] + " " + a[p % 10];
        }
        finalStr = str + " RUPEES AND " + paiseStr.trim() + " PAISE ONLY";
    }

    return finalStr.replace(/\s+/g, " ").trim();
}


    // with paisa handling

    
// Auto update Amount in Words
    document.getElementById("receipt_amount").addEventListener("input", e=>{
  document.getElementById("amount_in_words").value=inWords(e.target.value);
});

// Toggle Payment Fields
function togglePaymentFields(){
  let mode=document.getElementById("payMode").value;

  // hide all rows
  document.getElementById("bankNameRow").style.display="none";
  document.getElementById("utrNoRow").style.display="none";
  document.getElementById("depositBankRow").style.display = "none";
  document.getElementById("drawerBankRow").style.display = "none";
  document.getElementById("ddChequeRow").style.display="none";
  document.getElementById("creditCardRow").style.display="none";
  document.getElementById("receiptAmountRow").style.display="none";
  document.getElementById("amountWordsRow").style.display="none";

  // show according to mode
  if(mode==="CASH"){
    document.getElementById("receiptAmountRow").style.display="flex";
    document.getElementById("amountWordsRow").style.display="flex";
  }
  if(mode==="CHEQUE"){
    document.getElementById("depositBankRow").style.display = "flex";
    document.getElementById("drawerBankRow").style.display = "flex";
    document.getElementById("ddChequeRow").style.display="flex";
    document.getElementById("receiptAmountRow").style.display="flex";
    document.getElementById("amountWordsRow").style.display="flex";
  }
  if(mode==="CARD"){
    //document.getElementById("tidNoRow").style.display="flex";
    document.getElementById("creditCardRow").style.display="flex";
    document.getElementById("receiptAmountRow").style.display="flex";
    document.getElementById("amountWordsRow").style.display = "flex";
    //document.getElementById("depositBankRow").style.display = "flex";
    document.getElementById("utrNoRow").style.display = "flex";
    }
    if (mode === "IMPS") {
        document.getElementById("utrNoRow").style.display = "flex";
        //document.getElementById("depositBankRow").style.display="flex";
        document.getElementById("receiptAmountRow").style.display = "flex";
        document.getElementById("amountWordsRow").style.display = "flex";
    }
  if(mode==="NETBANKING" || mode==="UPI"){
    document.getElementById("utrNoRow").style.display="flex";
    //document.getElementById("depositBankRow").style.display="flex";
    document.getElementById("receiptAmountRow").style.display="flex";
    document.getElementById("amountWordsRow").style.display="flex";
  }
  if(mode==="RTGS"){
    //document.getElementById("bankNameRow").style.display="flex";
    document.getElementById("utrNoRow").style.display="flex";
    //document.getElementById("ddChequeRow").style.display="flex";
    document.getElementById("receiptAmountRow").style.display="flex";
    document.getElementById("amountWordsRow").style.display="flex";
  }
}

// Submit
function submitForm(e){
  e.preventDefault();
  if(currentForm==="sales") salesCounter++;
  else serviceCounter++;
  alert("Form submitted successfully!");
  switchForm(currentForm);
}

// Init
window.onload=()=>{switchForm("sales");togglePaymentFields();};
</script>
    </form>
</body>
</html>
