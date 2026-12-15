<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="WorkingHours.aspx.cs" Inherits="Admin_WorkingHours" Title="Admin: Working Hours" %>
<%--<%@ Register Src="~/Admin/UserControls/ucAdmin.ascx" TagPrefix="my" TagName="uc" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphAdmin" Runat="Server">  
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
<div runat="server">
  <table class="style1" align="left" width="90%">
        <tr>
            <td align="left" class="td-bg" colspan="5">
                &nbsp; Operational Hours</td>
        </tr>
        <tr>
            <td align="right" width="20%">
                &nbsp;</td>
            <td align="right" width="20%">
                &nbsp;</td>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="2">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right" width="10%">
                &nbsp;</td>
            <td align="left" width="10%">
                Location:</td>
            <td align="left">
                <asp:DropDownList ID="ddl_Location" runat="server" AutoPostBack="True" 
                    onselectedindexchanged="ddl_Location_SelectedIndexChanged">
                </asp:DropDownList>
            </td>
            <td align="left" colspan="2">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="right" colspan="4">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left" class="td-bg" width="2%">
                &nbsp;</td>
            <td align="left" class="td-bg" colspan="3" width="40%">
                Working Time</td>
            <td align="left">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="right" colspan="3">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:RadioButton ID="rbtn_24hrs" runat="server" GroupName="Wh" 
                    Text="Round the clock (24 hours)" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:RadioButton ID="rbtn_SelectWh" runat="server" GroupName="Wh" 
                    Text="Select Hours" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right"  >
                &nbsp;</td>
            <td align="right">
                Start Time:
            </td>
            <td align="left" width="2%" colspan="2">
               <asp:DropDownList ID="ddl_StartTimeHr" runat="server" style="width:50px">
                    <asp:ListItem Value="0">00</asp:ListItem>
                    <asp:ListItem Value="1">01</asp:ListItem>
                    <asp:ListItem Value="2">02</asp:ListItem>
                    <asp:ListItem Value="3">03</asp:ListItem>
                    <asp:ListItem Value="4">04</asp:ListItem>
                    <asp:ListItem Value="5">05</asp:ListItem>
                    <asp:ListItem Value="6">06</asp:ListItem>
                    <asp:ListItem Value="7">07</asp:ListItem>
                    <asp:ListItem Value="8">08</asp:ListItem>
                    <asp:ListItem Value="9">09</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                    <asp:ListItem>13</asp:ListItem>
                    <asp:ListItem>14</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>16</asp:ListItem>
                    <asp:ListItem>17</asp:ListItem>
                    <asp:ListItem>18</asp:ListItem>
                    <asp:ListItem>19</asp:ListItem>
                    <asp:ListItem>20</asp:ListItem>
                    <asp:ListItem>21</asp:ListItem>
                    <asp:ListItem>22</asp:ListItem>
                    <asp:ListItem>23</asp:ListItem>
                </asp:DropDownList>
                <asp:DropDownList ID="ddl_StartTimeMin" runat="server" style="width:50px">
                    <asp:ListItem>00</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>30</asp:ListItem>
                    <asp:ListItem>45</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="right" >
                &nbsp;</td>
            <td align="right">
                End Time:
            </td>
            <td align="left" colspan="2">
                <asp:DropDownList ID="ddl_EndTimeHr" runat="server"  style="width:50px">
                    <asp:ListItem Value="0">00</asp:ListItem>
                    <asp:ListItem Value="1">01</asp:ListItem>
                    <asp:ListItem Value="2">02</asp:ListItem>
                    <asp:ListItem Value="3">03</asp:ListItem>
                    <asp:ListItem Value="4">04</asp:ListItem>
                    <asp:ListItem Value="5">05</asp:ListItem>
                    <asp:ListItem Value="6">06</asp:ListItem>
                    <asp:ListItem Value="7">07</asp:ListItem>
                    <asp:ListItem Value="8">08</asp:ListItem>
                    <asp:ListItem Value="9">09</asp:ListItem>
                    <asp:ListItem>10</asp:ListItem>
                    <asp:ListItem>11</asp:ListItem>
                    <asp:ListItem>12</asp:ListItem>
                    <asp:ListItem>13</asp:ListItem>
                    <asp:ListItem>14</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>16</asp:ListItem>
                    <asp:ListItem>17</asp:ListItem>
                    <asp:ListItem>18</asp:ListItem>
                    <asp:ListItem>19</asp:ListItem>
                    <asp:ListItem>20</asp:ListItem>
                    <asp:ListItem>21</asp:ListItem>
                    <asp:ListItem>22</asp:ListItem>
                    <asp:ListItem>23</asp:ListItem>
                </asp:DropDownList>
                <asp:DropDownList ID="ddl_EndTimeMin" runat="server" style="width:50px">
                    <asp:ListItem>00</asp:ListItem>
                    <asp:ListItem>15</asp:ListItem>
                    <asp:ListItem>30</asp:ListItem>
                    <asp:ListItem>45</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="right" colspan="3">
                &nbsp;</td>
            <td align="left">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left" class="td-bg">
                &nbsp;</td>
            <td align="left" class="td-bg" colspan="3">
                Working Days
            </td>
            <td align="left">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="right" colspan="3">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_Monday" runat="server" Text="Monday" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_Tuesday" runat="server" Text="Tuesday" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_wednesday" runat="server" Text="Wednesday" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_Thursday" runat="server" Text="Thursday" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_Friday" runat="server" Text="Friday" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_Saturday" runat="server" Text="Saturday" />
            </td>
            <td>
                </td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="3">
                <asp:CheckBox ID="chk_Sunday" runat="server" Text="Sunday" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="right" colspan="3">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td align="left">
                &nbsp;</td>
            <td align="left" colspan="4">
                <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
            </td>
        </tr>
        <tr>
            <td align="right">
                &nbsp;</td>
            <td align="left" colspan="2">
                <asp:LinkButton ID="lbtn_Save" runat="server" BorderStyle="None" 
                    CssClass="lnkSubmit" onclick="lbtn_Save_Click">Save</asp:LinkButton>
            </td>
            <td align="right">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
</div>
</ContentTemplate>
</asp:UpdatePanel>
</asp:Content>
<%--<asp:Content ID="Content3" ContentPlaceHolderID="cphAdminLeft" Runat="Server">

    <my:uc ID="uc1" runat="server" />

</asp:Content>--%>