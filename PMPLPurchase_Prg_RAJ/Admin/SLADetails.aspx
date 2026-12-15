<%@ Page Language="C#" MasterPageFile="~/Admin/AdminPage.master" AutoEventWireup="true" CodeFile="SLADetails.aspx.cs" Inherits="Admin_SLADetails" Title="SLA Details" %>

<%--<%@ Register src="UserControls/ucAdmin.ascx" tagname="ucAdmin" tagprefix="uc1" %>
--%>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    </asp:Content>
<%--<asp:Content ID="cphAdminLeft" ContentPlaceHolderID="cphAdminLeft" Runat="Server">
    <uc1:ucAdmin ID="ucAdmin1" runat="server" />
</asp:Content>--%>
<asp:Content ID="Content3" ContentPlaceHolderID="cphAdmin" Runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table class="text-font" width="100%">
                <tr>
                    <td align="left" class="td-bg">
                        &nbsp;<asp:Literal ID="ltl_Head" runat="server" Text="Add New SLA" />
                    </td>
                </tr>
                <tr>
                    <td align="left">SLA Details</td>
                </tr>
                <tr>
                    <td>
                        <table style="width:100%;">
                            <tr>
                                <td align="right" width="25%">
                                    SLA Name:</td>
                                <td align="left">
                                    <asp:TextBox ID="txt_SlaName" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfv_SlaName" runat="server" 
                                        ControlToValidate="txt_SlaName" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td align="right">
                                    Description:</td>
                                <td align="left">
                                    <asp:TextBox ID="txt_Desc" runat="server" Width="250px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfv_Desc" runat="server" 
                                        ControlToValidate="txt_Desc" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                </td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="td-bg">
                        SLA Rules</td>
                </tr>
                <tr>
                    <td>
                        <table class="Border_Div" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td align="left" colspan="2">
                                    <asp:RadioButtonList ID="rbtnList_Match" runat="server" AutoPostBack="True" 
                                        onselectedindexchanged="rbtnList_Match_SelectedIndexChanged" 
                                        RepeatDirection="Horizontal" Width="60%">
                                        <asp:ListItem Selected="True" Value="AND">Match ALL of the following [AND]</asp:ListItem>
                                        <asp:ListItem Value="OR">Match ANY of the following [OR]</asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" colspan="2">
                                    <table style="width: 100%;">
                                        <tr>
                                            <td align="right" width="12%">
                                                Criteria:
                                            </td>
                                            <td width="20%">
                                                <asp:DropDownList ID="ddl_CriteriaName" runat="server" AutoPostBack="True" 
                                                    onselectedindexchanged="ddl_CriteriaName_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" Value="0">---- Select ----</asp:ListItem>
                                                    <asp:ListItem Value="Priority">Priority</asp:ListItem>
                                                    <asp:ListItem Value="LevelID">Level</asp:ListItem>
                                                    <asp:ListItem Value="DeptID">Department</asp:ListItem>
                                                    <asp:ListItem Value="CatID">Category</asp:ListItem>
                                                    <asp:ListItem Value="UserID">Requester</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                is</td>
                                            <td width="20%">
                                                <asp:DropDownList ID="ddl_CriteriaVal" runat="server">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lbtn_Add" runat="server" CssClass="lnkSubmit" 
                                                    onclick="lbtn_Add_Click" Width="80px" CausesValidation="False">Add To Rules</asp:LinkButton>
                                                &nbsp;<asp:Label ID="lbl_Msg0" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td height="10px">
                                    &nbsp;</td>
                                <td align="left">
                                    </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center">
                                    <asp:GridView ID="Gv_SlaRule" runat="server" AutoGenerateColumns="False" 
                            Width="98%" onrowdeleting="Gv_SlaRule_RowDeleting">
                                        <Columns>
                                            <asp:ButtonField CommandName="Delete" ImageUrl="~/images/imgdelete.jpg" 
                                    Text="Button" ButtonType="Image" />
                                            <asp:BoundField DataField="Crit_Op" HeaderText="Operator" />
                                            <asp:BoundField DataField="Crit_Name" HeaderText="Criteria Name" />
                                            <asp:BoundField DataField="Crit_Value" HeaderText="Value" />
                                            <asp:BoundField DataField="Criteria" HeaderText="Criteria" />
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" colspan="2">
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table class="Border_Div" style="width:100%;">
                            <tr>
                                <td height="10px" width="25%">
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td width="25%">
                                    &nbsp;Response Time:</td>
                                <td>
                                    <table cellpadding="0" cellspacing="0" width="50%">
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="ddl_RptDays" runat="server">
                                                    <asp:ListItem Selected="True">0</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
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
                                                    <asp:ListItem>24</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>26</asp:ListItem>
                                                    <asp:ListItem>27</asp:ListItem>
                                                    <asp:ListItem>28</asp:ListItem>
                                                    <asp:ListItem>29</asp:ListItem>
                                                    <asp:ListItem>30</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                Days</td>
                                            <td>
                                                <asp:DropDownList ID="ddl_RptHrs" runat="server">
                                                    <asp:ListItem Selected="True">0</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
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
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                Hours</td>
                                            <td>
                                                <asp:DropDownList ID="ddl_RptMin" runat="server">
                                                    <asp:ListItem Selected="True">0</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>20</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>30</asp:ListItem>
                                                    <asp:ListItem>35</asp:ListItem>
                                                    <asp:ListItem>40</asp:ListItem>
                                                    <asp:ListItem>45</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>55</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                Minutes</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;Resolution Time:</td>
                                <td>
                                    <table cellpadding="0" cellspacing="0" width="50%">
                                        <tr>
                                            <td>
                                                <asp:DropDownList ID="ddl_RstDays" runat="server">
                                                    <asp:ListItem Value="0" Selected="True">0</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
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
                                                    <asp:ListItem>24</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>26</asp:ListItem>
                                                    <asp:ListItem>27</asp:ListItem>
                                                    <asp:ListItem>28</asp:ListItem>
                                                    <asp:ListItem>29</asp:ListItem>
                                                    <asp:ListItem>30</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                Days</td>
                                            <td>
                                                <asp:DropDownList ID="ddl_RsttHrs" runat="server">
                                                    <asp:ListItem Selected="True">0</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>6</asp:ListItem>
                                                    <asp:ListItem>7</asp:ListItem>
                                                    <asp:ListItem>8</asp:ListItem>
                                                    <asp:ListItem>9</asp:ListItem>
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
                                            </td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                Hours</td>
                                            <td>
                                                &nbsp;</td>
                                            <td>
                                                <asp:DropDownList ID="ddl_RstMins" runat="server">
                                                    <asp:ListItem Selected="True">0</asp:ListItem>
                                                    <asp:ListItem>5</asp:ListItem>
                                                    <asp:ListItem>10</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                    <asp:ListItem>20</asp:ListItem>
                                                    <asp:ListItem>25</asp:ListItem>
                                                    <asp:ListItem>30</asp:ListItem>
                                                    <asp:ListItem>35</asp:ListItem>
                                                    <asp:ListItem>40</asp:ListItem>
                                                    <asp:ListItem>45</asp:ListItem>
                                                    <asp:ListItem>50</asp:ListItem>
                                                    <asp:ListItem>55</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                Minutes</td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:CheckBox ID="chk_Rs_Rp" runat="server" 
                                        Text="Should be resolved/responded irrespective of working hours" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" height="10px">
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="left" id="restd" runat="server">
                        If response time is elapsed then escalate:</td>
                </tr>
                <tr>
                    <td align="left">
                        <div class="Border_Div" visible="false" id="resdiv" runat="server">
                            <asp:Panel ID="pnl_LEscHeader" runat="server" CssClass="pnlHeader">
                                <asp:CheckBox ID="chk_LavelEsc" runat="server" 
                                    Text="Enable Lavel-1  Escalation" AutoPostBack="True" 
                                    oncheckedchanged="chk_LavelEsc_CheckedChanged" />
                            </asp:Panel>
                            <asp:Panel ID="pnl_LEsc" runat="server" CssClass="pnlBody">
                                <table cellpadding="0" cellspacing="0" align="center" width="99%">
                                    <tr>
                                        <td align="right" width="25%">
                                            Escalate To:</td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddl_LEsc" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_LEsc" runat="server" 
                                                ControlToValidate="ddl_LEsc" Display="Dynamic" ErrorMessage="*" 
                                                InitialValue="0"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10">
                                            &nbsp;</td>
                                        <td align="left">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            Escalate After:&nbsp;</td>
                                        <td align="left" nowrap="nowrap">
                                            <table cellpadding="0" cellspacing="0" width="50%">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_LDays" runat="server">
                                                            <asp:ListItem Selected="True">0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                            <asp:ListItem>24</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>26</asp:ListItem>
                                                            <asp:ListItem>27</asp:ListItem>
                                                            <asp:ListItem>28</asp:ListItem>
                                                            <asp:ListItem>29</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Days</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_LHrs" runat="server">
                                                            <asp:ListItem Selected="True">0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                    </td>
                                                    <td>
                                                        Hours</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_LMin" runat="server">
                                                            <asp:ListItem Selected="True">0</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                            <asp:ListItem>35</asp:ListItem>
                                                            <asp:ListItem>40</asp:ListItem>
                                                            <asp:ListItem>45</asp:ListItem>
                                                            <asp:ListItem>50</asp:ListItem>
                                                            <asp:ListItem>55</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Minutes</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10px">
                                            &nbsp;</td>
                                        <td align="left" nowrap="nowrap">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        </td>
                </tr>
                <tr>
                    <td align="left">
                        If resolution time is elapsed then escalate:</td>
                </tr>
                <tr>
                    <td>
                        <div class="Border_Div">
                            <asp:Panel ID="pnl_L1EscHeader" runat="server" CssClass="pnlHeader">
                                <asp:CheckBox ID="chk_Lavel1Esc" runat="server" AutoPostBack="True" 
                                    oncheckedchanged="chk_Lavel1Esc_CheckedChanged" 
                                    Text="Enable Lavel-1 Escalation" />
                            </asp:Panel>
                            <asp:Panel ID="pnl_L1Esc" runat="server" CssClass="pnlBody">
                                <table align="center" cellpadding="0" cellspacing="0" width="99%">
                                    <tr>
                                        <td align="right" width="25%">
                                            Escalate To:
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddl_L1Esc" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_L1Esc" runat="server" 
                                                ControlToValidate="ddl_LEsc" Display="Dynamic" ErrorMessage="*" 
                                                InitialValue="0"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10">
                                            &nbsp;</td>
                                        <td align="left">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            Escalate After:</td>
                                        <td align="left" nowrap="nowrap">
                                            <table cellpadding="0" cellspacing="0" width="50%">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L1Days" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                            <asp:ListItem>24</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>26</asp:ListItem>
                                                            <asp:ListItem>27</asp:ListItem>
                                                            <asp:ListItem>28</asp:ListItem>
                                                            <asp:ListItem>29</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Days</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L1Hrs" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                    </td>
                                                    <td>
                                                        Hours</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L1Min" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                            <asp:ListItem>35</asp:ListItem>
                                                            <asp:ListItem>40</asp:ListItem>
                                                            <asp:ListItem>45</asp:ListItem>
                                                            <asp:ListItem>50</asp:ListItem>
                                                            <asp:ListItem>55</asp:ListItem>
                                                            <asp:ListItem>60</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Minutes</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10px">
                                            &nbsp;</td>
                                        <td align="left" nowrap="nowrap">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div class="Border_Div">
                            <asp:Panel ID="pnl_L2EscHeader" runat="server" CssClass="pnlHeader">
                                <asp:CheckBox ID="chk_Lavel2Esc" runat="server" AutoPostBack="True" 
                                    oncheckedchanged="chk_Lavel2Esc_CheckedChanged" 
                                    Text="Enable Lavel-2  Escalation" />
                            </asp:Panel>
                            <asp:Panel ID="pnl_L2Esc" runat="server" CssClass="pnlBody">
                                <table align="center" cellpadding="0" cellspacing="0" width="99%">
                                    <tr>
                                        <td align="right" width="25%">
                                            Escalate To:
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddl_L2Esc" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_L2Esc" runat="server" 
                                                ControlToValidate="ddl_L2Esc" Display="Dynamic" ErrorMessage="*" 
                                                InitialValue="0"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10">
                                            &nbsp;</td>
                                        <td align="left">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            Escalate After:</td>
                                        <td align="left" nowrap="nowrap">
                                            <table cellpadding="0" cellspacing="0" width="50%">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L2Days" runat="server">
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem Selected="True">0</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>11</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>13</asp:ListItem>
                                                            <asp:ListItem>12</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>14</asp:ListItem>
                                                            <asp:ListItem>17</asp:ListItem>
                                                            <asp:ListItem>16</asp:ListItem>
                                                            <asp:ListItem>19</asp:ListItem>
                                                            <asp:ListItem>18</asp:ListItem>
                                                            <asp:ListItem>21</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>23</asp:ListItem>
                                                            <asp:ListItem>22</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>24</asp:ListItem>
                                                            <asp:ListItem>27</asp:ListItem>
                                                            <asp:ListItem>26</asp:ListItem>
                                                            <asp:ListItem>29</asp:ListItem>
                                                            <asp:ListItem>28</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Days</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L2Hrs" runat="server">
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem Selected="True">0</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>11</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>13</asp:ListItem>
                                                            <asp:ListItem>12</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>14</asp:ListItem>
                                                            <asp:ListItem>17</asp:ListItem>
                                                            <asp:ListItem>16</asp:ListItem>
                                                            <asp:ListItem>19</asp:ListItem>
                                                            <asp:ListItem>18</asp:ListItem>
                                                            <asp:ListItem>21</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>23</asp:ListItem>
                                                            <asp:ListItem>22</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Hours</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L2Min" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                            <asp:ListItem>35</asp:ListItem>
                                                            <asp:ListItem>40</asp:ListItem>
                                                            <asp:ListItem>45</asp:ListItem>
                                                            <asp:ListItem>50</asp:ListItem>
                                                            <asp:ListItem>55</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Minutes</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10px">
                                            &nbsp;</td>
                                        <td align="left" nowrap="nowrap">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div class="Border_Div">
                            <asp:Panel ID="pnl_L3EscHeader" runat="server" CssClass="pnlHeader">
                                <asp:CheckBox ID="chk_Lavel3Esc" runat="server" AutoPostBack="True" 
                                    oncheckedchanged="chk_Lavel3Esc_CheckedChanged" 
                                    Text="Enable Lavel-3 Escalation" />
                            </asp:Panel>
                            <asp:Panel ID="pnl_L3Esc" runat="server" CssClass="pnlBody">
                                <table align="center" cellpadding="0" cellspacing="0" width="99%">
                                    <tr>
                                        <td align="right" width="25%">
                                            Escalate To:
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddl_L3Esc" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_L3Esc" runat="server" 
                                                ControlToValidate="ddl_L3Esc" Display="Dynamic" ErrorMessage="*" 
                                                InitialValue="0"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10px">
                                            &nbsp;</td>
                                        <td align="left">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            Escalate After:</td>
                                        <td align="left" nowrap="nowrap">
                                            <table cellpadding="0" cellspacing="0" width="50%">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L3Days" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                            <asp:ListItem>24</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>26</asp:ListItem>
                                                            <asp:ListItem>27</asp:ListItem>
                                                            <asp:ListItem>28</asp:ListItem>
                                                            <asp:ListItem>29</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Days</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L3Hrs" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                    </td>
                                                    <td>
                                                        Hours</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L3Min" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                            <asp:ListItem>35</asp:ListItem>
                                                            <asp:ListItem>40</asp:ListItem>
                                                            <asp:ListItem>45</asp:ListItem>
                                                            <asp:ListItem>50</asp:ListItem>
                                                            <asp:ListItem>55</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Minutes</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10px">
                                            &nbsp;</td>
                                        <td align="left" nowrap="nowrap">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <div class="Border_Div">
                            <asp:Panel ID="pnl_L4EscHeader" runat="server" CssClass="pnlHeader">
                                <asp:CheckBox ID="chk_Lavel4Esc" runat="server" AutoPostBack="True" 
                                    oncheckedchanged="chk_Lavel4Esc_CheckedChanged" 
                                    Text="Enable Lavel-4  Escalation" />
                            </asp:Panel>
                            <asp:Panel ID="pnl_L4Esc" runat="server" CssClass="pnlBody">
                                <table align="center" cellpadding="0" cellspacing="0" width="99%">
                                    <tr>
                                        <td align="right" width="25%">
                                            Escalate To:</td>
                                        <td align="left">
                                            <asp:DropDownList ID="ddl_L4Esc" runat="server">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="rfv_L4Esc" runat="server" 
                                                ControlToValidate="ddl_L4Esc" Display="Dynamic" ErrorMessage="*" 
                                                InitialValue="0"></asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10">
                                            &nbsp;</td>
                                        <td align="left">
                                            &nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            Escalate After:
                                        </td>
                                        <td align="left" nowrap="nowrap">
                                            <table cellpadding="0" cellspacing="0" width="50%">
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L4Days" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                            <asp:ListItem>24</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>26</asp:ListItem>
                                                            <asp:ListItem>27</asp:ListItem>
                                                            <asp:ListItem>28</asp:ListItem>
                                                            <asp:ListItem>29</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Days</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L4Hrs" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>1</asp:ListItem>
                                                            <asp:ListItem>2</asp:ListItem>
                                                            <asp:ListItem>3</asp:ListItem>
                                                            <asp:ListItem>4</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>6</asp:ListItem>
                                                            <asp:ListItem>7</asp:ListItem>
                                                            <asp:ListItem>8</asp:ListItem>
                                                            <asp:ListItem>9</asp:ListItem>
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
                                                    </td>
                                                    <td>
                                                        Hours</td>
                                                    <td>
                                                        <asp:DropDownList ID="ddl_L4Min" runat="server">
                                                            <asp:ListItem>0</asp:ListItem>
                                                            <asp:ListItem>5</asp:ListItem>
                                                            <asp:ListItem>10</asp:ListItem>
                                                            <asp:ListItem>15</asp:ListItem>
                                                            <asp:ListItem>20</asp:ListItem>
                                                            <asp:ListItem>25</asp:ListItem>
                                                            <asp:ListItem>30</asp:ListItem>
                                                            <asp:ListItem>35</asp:ListItem>
                                                            <asp:ListItem>40</asp:ListItem>
                                                            <asp:ListItem>45</asp:ListItem>
                                                            <asp:ListItem>50</asp:ListItem>
                                                            <asp:ListItem>55</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td>
                                                        Minutes</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td height="10px">
                                            &nbsp;</td>
                                        <td align="left" nowrap="nowrap">
                                            &nbsp;</td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lbl_Msg" runat="server" SkinID="RedLableSkin"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:LinkButton ID="lbtn_AddSLA" runat="server" CssClass="lnkSubmit" Width="60px" 
                            onclick="lbtn_AddSLA_Click">Add 
                        SLA</asp:LinkButton>
                        &nbsp;
                        <asp:LinkButton ID="lbtn_Cancel" runat="server" CssClass="lnkSubmit" 
                            Width="60px" onclick="lbtn_Cancel_Click" CausesValidation="False">Cancel</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp;</td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

