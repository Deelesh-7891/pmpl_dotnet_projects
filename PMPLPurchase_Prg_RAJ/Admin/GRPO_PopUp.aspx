<%@ Page Language="C#" AutoEventWireup="true" CodeFile="GRPO_PopUp.aspx.cs" Inherits="Admin_GRPO_PopUp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
    </style>

    <script src="../js/jquery-1.4.2.js" type="text/javascript"></script>
    <script src="../js/jquery-1.4.2.min.js" type="text/javascript"></script>
    <script  type="text/javascript" language="javascript">
    var ParmA,ParamB;
    var check=0;
    function SetUniqueRadioButton1(strGroupName, current,txt1,txt2)
    {
        $("input[name$='" + strGroupName + "']").attr('checked', false);
        current.checked = true;
        alert(txt1);
        ParmA=txt1;
        ParamB=txt2;
        check=1;          
    } 
    function Done()
    {
        if(check==1)
        {
            var P1 = ParmA;
            var P2 = ParamB;            
            var MyArgs = new Array(P1, P2);
            window.returnValue = MyArgs;
        }
        else
        {
            window.returnValue=null;
        }
        window.close();
    }
    
    </script>
    
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <table align="center" cellpadding="0" cellspacing="0" class="style1">
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td>
                    <asp:GridView ID="gv_VendDetails" runat="server" AutoGenerateColumns="False" 
                        Width="100%" onrowdatabound="gv_VendDetails_RowDataBound">
                        <Columns>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:RadioButton ID="rbtn" GroupName="MyGroupName" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="VendID" HeaderText="VendID"/>
                            <asp:BoundField DataField="VendCode" HeaderText="VendCode"/>
                            <asp:BoundField DataField="VendName" HeaderText="VendName"/>
                            <asp:BoundField DataField="Address" HeaderText="Address"/>
                            <asp:BoundField DataField="ContPerson1" HeaderText="ContPerson1"/>
                            <asp:BoundField DataField="Mobile1" HeaderText="Mobile1"/>
                            <asp:BoundField DataField="EmailID1" HeaderText="EmailID1"/>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <button onclick="Done();" type="button">OK</button>&nbsp;</td>
                    
            </tr>
            <tr>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    
    </div>
    </form>
</body>
</html>
