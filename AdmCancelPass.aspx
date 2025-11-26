<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdmCancelPass.aspx.cs" Inherits="CorporatePassBooking.AdmCancelPass" EnableEventValidation="false" %>

<%@ Register Assembly="System.Web.Entity, Version=3.5.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089"
    Namespace="System.Web.UI.WebControls" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>
    <link type="text/css" rel="stylesheet" href="Styles.css" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js" type="text/javascript"></script>
    <script src="jquery.livequery.js" type="text/javascript"></script>
    <script src="jquery.js" type="text/javascript"></script>
    <script src="jquery.bubblepopup.v2.3.1.min.js" type="text/javascript"></script>

    
</head>
<body style="margin: 0px">
  <form id="form1" runat="server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>    
    <script type = "text/javascript">
        function SetContextKey_aceStaffEmailID() {
            $find('<%= aceStaffEmailID.ClientID %>').set_contextKey("<%= CorporatePassBooking.Utility.GetSessionRandomKey() %>");
        }
        function SetContextKey_aceStaffName() {
            $find('<%= aceStaffName.ClientID %>').set_contextKey("<%= CorporatePassBooking.Utility.GetSessionRandomKey() %>");
        }
    </script>
    <div class="mainUI">
           <table width="800px" cellpadding="0" cellspacing="0" border="0">
                <tr><td><img src="Images/corporatebooking.jpg" width="800" height="94"></img></td></tr>
                <tr align="left">
                    <td class="ms-toolbar" align="left" nowrap="true">
                        <table border="0"  class="ms-toolbar-table">
                            <tr>
                                <td>&nbsp;<a id="GoToCorpPassStaffView" href="Default.aspx" target="_self"  class="ms-toolbar">&lt;&lt; Go back<br /></a></td>
                                <td>|</td>
                                <td>&nbsp;<a id="refBookOnBehalf" href="AdmBookPass.aspx" target="_self"  class="ms-toolbar">Book on-behalf<br /></a></td>
                                <td>|</td>
                                <td>&nbsp;<a id="refCancelOnBehalf" href="AdmCancelPass.aspx" target="_self"  class="ms-toolbar">Search/Cancel on-behalf<br /></a></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table width="800px" cellpadding="0" cellspacing="0" border="0" style="font-family: Verdana,sans-serif;font-size: 8pt;">
                <tr>
                    <td>&nbsp;<div style="font-family: Verdana,sans-serif;font-size: 12pt; font-weight:bold;">ADMINISTRATOR > Search/Cancel on-behalf</div>&nbsp;</td>
                </tr>
            </table>
           
            <table cellpadding="1" cellspacing="1" class="ms-popup" border="0">
                <tr>
                    <td width="20"></td>
                    <td width="100" align="left"><span class="ControlLabel">Corporate Pass</span></td>
                    <td width="5"></td>
                    <td>
                        <asp:DropDownList ID="cboPassTypeFilter" DataTextField="CorpPassNm" DataValueField="CorpPassId" runat="server" />
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td width="20"></td>
                    <td width="100" align="left"><span class="ControlLabel">Staff Email ID</span></td>
                    <td width="5"></td>
                    <td>
                        <asp:TextBox ID="txtStaffEmailID" cssclass="ms-popup" runat="server" onkeyup = "SetContextKey_aceStaffEmailID();"
                            Width="204px" ></asp:TextBox><asp:AutoCompleteExtender ID="aceStaffEmailID"
                                runat="server" ServiceMethod="SuggestStaffEmailID"
                        TargetControlID="txtStaffEmailID" UseContextKey="True" MinimumPrefixLength="3">
                            </asp:AutoCompleteExtender>
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td width="20"></td>
                    <td width="100" align="left"><span class="ControlLabel">Staff Name</span></td>
                    <td width="5">
                    </td>
                    <td>
                        <asp:TextBox ID="txtStaffName" cssclass="ms-popup" runat="server" onkeyup = "SetContextKey_aceStaffName();"
                            Width="204px" ></asp:TextBox><asp:AutoCompleteExtender ID="aceStaffName"
                                runat="server"  ServiceMethod="SuggestStaffName"
                        TargetControlID="txtStaffName" UseContextKey="True" MinimumPrefixLength="3">
                            </asp:AutoCompleteExtender>
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td width="20">
                        <asp:RadioButton ID="rbtnCollectDate" GroupName="rbtnDateSelection" runat="server" Checked="true" 
                            oncheckedchanged="rbtnCollectDate_CheckedChanged" AutoPostBack="true" />
                    </td>
                    <td width="100" align="left"><span class="ControlLabel">Collection Date</span></td>
                    <td width="5"></td>
                    <td>
                        <asp:TextBox ID="txtCollectDt" cssclass="ms-popup" Width="70px" runat="server" />
                        <asp:ImageButton ID="imgBtnCollectDt" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" />
                        <asp:CalendarExtender ID="calExtCollectDt" Format="dd-MMM-yyyy" TargetControlID="txtCollectDt" PopupButtonID="imgBtnCollectDt" runat="server" />
                        &nbsp;&nbsp;to&nbsp;&nbsp;
                        <asp:TextBox ID="txtCollectDtTo" cssclass="ms-popup" Width="70px" runat="server"></asp:TextBox>
                        <asp:ImageButton ID="imgBtnCollectDtTo" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" />
                        <asp:CalendarExtender ID="calExtCollectDtTo" Format="dd-MMM-yyyy" TargetControlID="txtCollectDtTo" PopupButtonID="imgBtnCollectDtTo" runat="server" />
                    </td>
                    <td width="200">
                        <asp:LinkButton cssclass="buttonDiv" ID="btnCollectEmail" runat="server" onclick="btnCollectEmail_Click" Enabled="false">Send Collection Reminder</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td width="20">
                        <asp:RadioButton ID="rbtnReturnDate" GroupName="rbtnDateSelection" runat="server" Checked="false" 
                            oncheckedchanged="rbtnReturnDate_CheckedChanged" AutoPostBack="true"  />
                    </td>
                    <td width="100" align="left"><span class="ControlLabel">Return Date</span></td>
                    <td width="5"></td>
                    <td>
                        <asp:TextBox ID="txtReturnDt" cssclass="ms-popup" Width="70px" runat="server" Enabled="false" />
                        <asp:ImageButton ID="imgBtnReturnDt" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" />
                        <asp:CalendarExtender ID="calExtReturnDt" Format="dd-MMM-yyyy" TargetControlID="txtReturnDt" PopupButtonID="imgBtnReturnDt" runat="server" Enabled="false"/>
                        &nbsp;&nbsp;to&nbsp;&nbsp;
                        <asp:TextBox ID="txtReturnDtTo" cssclass="ms-popup" Width="70px" runat="server" Enabled="false" ></asp:TextBox>
                        <asp:ImageButton ID="imgBtnReturnDtTo" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" />
                        <asp:CalendarExtender ID="calExtReturnDtTo" Format="dd-MMM-yyyy" TargetControlID="txtReturnDtTo" PopupButtonID="imgBtnReturnDtTo" runat="server" Enabled="false"/>
                    </td>
                    <td width="200">
                        <asp:LinkButton cssclass="buttonDiv" ID="btnReturnEmail" runat="server" onclick="btnReturnEmail_Click" Enabled="false">Send Return Reminder</asp:LinkButton>
                    </td>
                </tr>
                
                <tr>
                    <td width="20">
                    </td>
                    <td width="100" align="right"></td>
                    <td width="5"></td>
                    <td>
                    <table width="100%">
                        <tr>
                            <td align="left">
                                <asp:LinkButton cssclass="buttonDiv positive" ID="btnReset" runat="server" 
                                onclick="btnReset_Click">Reset</asp:LinkButton>
                            </td>
                            <td align="right">
                                <asp:LinkButton cssclass="buttonDiv positive" ID="btnSearch" runat="server" 
                                onclick="btnSearch_Click">Search</asp:LinkButton>
                            </td>
                        </tr>
                    </table>

                    </td>
                    <td width="100"></td>
                </tr>
            </table>
            <p /><hr /><p />
             <div class="WinBorder"  style="left: 140px; top: 23px; width: 700px;">
            <div class="WinHeader">
                <div class="winHeaderInner"><h2>&nbsp;&nbsp;Search/Cancel Booking</h2></div>
            </div>
            <div class="winHeaderInner">
                <table class="ms-popup">
                <tr>
                <td width="1%"></td>
                <td>
                    <asp:Label ID="lblMyBooking" runat="server" Visible="false"></asp:Label>
                    <asp:GridView ID="grdvwCorporatePasses" AllowPaging="true" PageSize="10" AutoGenerateColumns="false" runat="server" OnPageIndexChanging="OnPageIndexChanging" OnRowCommand="OnRowCommand" DataKeyNames="CorpPassReqID"
                    BackColor="White" BorderColor="#CCCCCC" 
                    BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="680px">
                    <RowStyle ForeColor="#000066" />
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#191970" HorizontalAlign="Left" Font-Bold="True" ForeColor="White" />  
                        <Columns>
                            <asp:BoundField DataField="ReqNm" HeaderText="Booked by" />
                            <asp:BoundField DataField="EmpNbr" HeaderText="Employee#" />
                            <asp:BoundField DataField="CorpPassNm" HeaderText="Corporate Pass" />
                            <asp:BoundField DataField="LoanDt" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Visit Date" />
                            <%--<asp:BoundField DataField="ExpectedCollectDt" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Collection Date" />
                            <asp:BoundField DataField="ExpectedReturnDt" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Return Date" />--%>
                            <asp:BoundField DataField="ReqNoPass" HeaderText="No of Pass" />
                            <asp:BoundField DataField="ReqTel" HeaderText="Contact No" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnDelete" Runat="server" CommandArgument='<%# Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(Eval("CorpPassReqID").ToString()) %>' OnClientClick="return confirm('Are you sure you want to cancel the booking?');" CommandName="DeleteCorporatePass" Font-Underline="true">Cancel</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
                </table>
            </div>
            <div class="winFooter">
                    
            </div> 
         </div>
        
   </div>
  </form>
</body>
</html>
