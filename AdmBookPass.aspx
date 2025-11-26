<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdmBookPass.aspx.cs" Inherits="CorporatePassBooking.AdmBookPass" EnableEventValidation="false" %>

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
    <script type="text/javascript"> 
<!--
        function pageLoad() {
            $(document).ready(function() {
                //document.getElementById('divScrollInner').style.height = (screen.availHeight - '480') + 'px';
                var textAvailable = $('.CalEvent').attr("Available");
                if (textAvailable != null) {
                    $('.CalEvent').CreateBubblePopup();
                    $('.CalEvent').mouseover(function() {
                        var button = $(this);
                        var textButton = button.attr("Available");
                        button.ShowBubblePopup({
                            position: 'top',
                            align: 'center',
                            innerHtml: textButton,
                            innerHtmlStyle: { color: '#FFFFFF', 'text-align': 'center' },
                            themeName: 'all-black',
                            themePath: 'images/jquerybubblepopup-theme'
                        });
                    });
                }
            });
        }

        
//-->
   
</script>

</head>
<body style="margin: 0px">


  <form id="form1" runat="server">

  <div>
  <%if (lblMessage.Text == ""){%>
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>    
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">   
      <ContentTemplate> 
        <div class="mainUI">
           <table width="800px" cellpadding="0" cellspacing="0" border="0">
                <tr><td><img src="Images/corporatebooking.jpg" width="800" height="94"></img></td></tr>
                <tr align="left">
                    <td class="ms-toolbar" align="left" nowrap="true">
                        <table border="0" class="ms-toolbar-table">
                            <tr>
                                <td>&nbsp;<a id="GoToCorpPassStaffView" href="Default.aspx" target="_self"  class="ms-toolbar">&lt;&lt; Go back</a></td>
                                <td>|</td>
                                <td>&nbsp;<a id="refBookOnBehalf" href="AdmBookPass.aspx" target="_self"  class="ms-toolbar">Book on-behalf</a></td>
                                <td>|</td>
                                <td>&nbsp;<a id="refCancelOnBehalf" href="AdmCancelPass.aspx" target="_self"  class="ms-toolbar">Search/Cancel on-behalf</a></td>
                                
                            </tr>
                        </table>
                    </td>
                </tr>
               
            </table>
            
            <table width="800px" cellpadding="0" cellspacing="0" border="0" style="font-family: Verdana,sans-serif;font-size: 8pt;">
                
                <tr>
                    <td>&nbsp;<div style="font-family: Verdana,sans-serif;font-size: 12pt; font-weight:bold;">ADMINISTRATOR > Book on-behalf</div>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <table border="0" cellpadding="1" cellspacing="1" style="font-size:10px">
                            <tr>
                                <td>
                                    Check pass availability: 
                                </td>
                                <td>
                                    <asp:DropDownList ID="cboPassTypeFilter" DataTextField="CorpPassNm" DataValueField="CorpPassId" runat="server" OnSelectedIndexChanged="cboPassTypeFilter_SelectedIndexChanged" AutoPostBack="true"/>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                 
                <tr>
                    <td valign="top" nowrap>
                        <table id="tblCalNavigator" style="width: 100%;">
                            <tr>
                                <td class="ms-titlearea" align="left" style="width: 270px"><asp:LinkButton CssClass="ms-sitemapdirectional" ID="lnkBtnPrevMonth" runat="server" OnClick="lnkBtnPrevMonth_Click" /></td>
                                <td class="ms-titlearea" align="center" style="width: 270px"><asp:LinkButton CssClass="ms-sitemapdirectional" ID="lnkBtnCurrMonth" runat="server" OnClick="lnkBtnCurrMonth_Click" /></td>
                                <td class="ms-titlearea" align="right"><asp:LinkButton CssClass="ms-sitemapdirectional" ID="lnkBtnNextMonth" runat="server" OnClick="lnkBtnNextMonth_Click" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            
            <table id="tblCalendar" runat="server" border="0" width="100%" cellpadding="0" cellspacing="0">
                <tr id="Tr1" runat="server">
                    <th id="Th1" runat="server" class="ms-ToolStrip">
                        Sunday
                    </th>
                    <th id="Th2" runat="server" class="ms-ToolStrip">
                        Monday
                    </th>
                    <th id="Th3" runat="server" class="ms-ToolStrip">
                        Tuesday
                    </th>
                    <th id="Th4" runat="server" class="ms-ToolStrip">
                        Wednesday
                    </th>
                    <th id="Th5" runat="server" class="ms-ToolStrip">
                        Thursday
                    </th>
                    <th id="Th6" runat="server" class="ms-ToolStrip">
                        Friday
                    </th>
                    <th id="Th7" runat="server" class="ms-ToolStrip">
                        Saturday
                    </th>
                </tr>
                <tr id="Tr2" runat="server">
                    <td id="Td1" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel1" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay1" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td2" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel2" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay2" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td3" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel3" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay3" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td4" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel4" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay4" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td5" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel5" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay5" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td6" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel6" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay6" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td7" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel7" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay7" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                </tr>
                <tr id="Tr3" runat="server">
                    <td id="Td8" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel8" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay8" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td9" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel9" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay9" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td10" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel10" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay10" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td11" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel11" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay11" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td12" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel12" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay12" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td13" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel13" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay13" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td14" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel14" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay14" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                </tr>
                <tr id="Tr4" runat="server">
                    <td id="Td15" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel15" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay15" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td16" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel16" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay16" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td17" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel17" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay17" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td18" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel18" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay18" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td19" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel19" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay19" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td20" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel20" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay20" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td21" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel21" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay21" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                </tr>
                <tr id="Tr5" runat="server">
                    <td id="Td22" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel22" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay22" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td23" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel23" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay23" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td24" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel24" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay24" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td25" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel25" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay25" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td26" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel26" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay26" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td27" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel27" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay27" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td28" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel28" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay28" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                </tr>
                <tr id="Tr6" runat="server">
                    <td id="Td29" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel29" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay29" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td30" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel30" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay30" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td31" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel31" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay31" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td32" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel32" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay32" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td33" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel33" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay33" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td34" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel34" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay34" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td35" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel35" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay35" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                </tr>
                <tr id="Tr7" runat="server">
                    <td id="Td36" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel36" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay36" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td37" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel37" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay37" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td38" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel38" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay38" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td39" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel39" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay39" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td40" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel40" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay40" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td41" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel41" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay41" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                    <td id="Td42" runat="server" class="ms-titlearea" valign="top">
                        <asp:Panel ID="Panel42" runat="server" CssClass="CalDay">
                            <asp:LinkButton ID="lnkBtnDay42" runat="server" CssClass="CalDayLabel" OnClick="lnkBtnNewBooking_Click"></asp:LinkButton>
                        </asp:Panel>
                    </td>
                </tr>
            </table>
        </div>
        
        <asp:ModalPopupExtender ID="ModalPopupExtViewAlert" runat="server" 
            TargetControlID="lnkBtnViewAlert"
            PopupControlID="divViewAlert" 
            BackgroundCssClass="popUpStyle" 
            DropShadow="true"
            PopupDragHandleControlID="panelDragHandle"
            cancelcontrolid="btnCancelViewAlert" 
        />
        
        <div id="divViewAlert" style="display:none;">
            <div class="WinBorder"  style="left: 10px; top: 23px; width: 400px;">
                <div class="WinHeader">
                    <div class="winHeaderInner"><h2>&nbsp;&nbsp;Alert</h2></div>
                </div>
                <div class="winHeaderInner">
                <table class="ms-popup"><tr><td><img src='Images/warning.jpg' alt='' style="height: 50px; width: 53px" /></td><td><asp:Label ID="lblViewAlert" runat="server" Text="You have reached your quota of 12 successful bookings for this calender year. You will not be able to make any bookings for this year."></asp:Label></td></tr></table>
                </div>
                <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton ID="lnkBtnViewAlert" runat="server" style="display:none" Text="ViewAlert"></asp:LinkButton>
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelViewAlert" runat="server">Close</asp:LinkButton>
                    </div>
                </div> 
            </div>
        </div>
        
        <asp:ModalPopupExtender ID="ModalPopupNewBookingInfo" runat="server" 
            TargetControlID="lnkBtnNewBookingInfo"
            PopupControlID="divNewBookingInfo" 
            BackgroundCssClass="popUpStyle" 
            DropShadow="true"
            PopupDragHandleControlID="panelDragHandle"
            cancelcontrolid="btnCancelNewBookingInfo" 
        />
        
        <div id="divNewBookingInfo" style="display:none;">
            <div class="WinBorder"  style="left: 10px; top: 23px; width: 400px;">
                <div class="WinHeader">
                    <div class="winHeaderInner"><h2>&nbsp;&nbsp;Error</h2></div>
                </div>
                <div class="winHeaderInner">
                <table class="ms-popup"><tr><td><img src='Images/warning.jpg' alt='' style="height: 50px; width: 53px" /></td><td><asp:Label ID="lblNewBookingInfo" runat="server" Text=""></asp:Label></td></tr></table>
                </div>
                <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton ID="lnkBtnNewBookingInfo" runat="server" style="display:none" Text="ViewAlert"></asp:LinkButton>
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelNewBookingInfo" runat="server">Close</asp:LinkButton>
                    </div>
                </div> 
            </div>
        </div>
        
        <asp:ModalPopupExtender ID="ModalPopupNewBookingSuccess" runat="server" 
            TargetControlID="lnkBtnNewBookingSuccess"
            PopupControlID="divNewBookingSuccess" 
            BackgroundCssClass="popUpStyle" 
            DropShadow="true"
            PopupDragHandleControlID="panelDragHandle"
            cancelcontrolid="btnCancelNewBookingSuccess" 
        />
        
        <div id="divNewBookingSuccess" style="display:none;">
            <div class="WinBorder"  style="left: 10px; top: 23px; width: 400px;">
                <div class="WinHeader">
                    <div class="winHeaderInner"><h2>&nbsp;&nbsp;Booking Confirmation</h2></div>
                </div>
                <div class="winHeaderInner">
                <table class="ms-popup"><tr><td><asp:Label ID="lblNewBookingSuccess" runat="server" Text=""></asp:Label></td></tr></table>
                </div>
                <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton ID="lnkBtnNewBookingSuccess" runat="server" style="display:none" Text="ViewAlert"></asp:LinkButton>
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelNewBookingSuccess" runat="server">Close</asp:LinkButton>
                    </div>
                </div> 
            </div>
        </div>
        
        <asp:ModalPopupExtender ID="ModalPopupExtNewBooking" runat="server"
            TargetControlID="lnkBtnNewBooking" 
            PopupControlID="divNewBooking" 
            BackgroundCssClass="popUpStyle" 
            PopupDragHandleControlID="panelDragHandle"
            DropShadow="false"
            cancelcontrolid="btnCancelNewBooking" 
        />
      
       <div id="divNewBooking" style="display:none;">
        <div class="WinBorder"  style="left: 140px; top: 23px; width: 510px;">
            <div class="WinHeader">
                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                    <tr>
                        <td>
                            <div class="winHeaderInner">
                            <caption>
                                &nbsp;&nbsp;<h2>Create New Booking</h2>
                            </caption>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
            
            <div class="winHeaderInner"> 
                <asp:ValidationSummary ID="valSummary" CssClass="errorMsg" runat="server"  ForeColor="White" DisplayMode="BulletList" ShowSummary="true" ValidationGroup="valGrpNewBooking" />
                
                    <table cellpadding="1" cellspacing="1" class="ms-popup">
                        <asp:CustomValidator ID="cusVal" EnableClientScript="true" runat="server" ValidationGroup="valGrpNewBooking" Display="none" OnServerValidate="CusValidation"></asp:CustomValidator>
                 
                        <tr>
                            <td width="32%" align="right"><strong>Corporate Pass</strong></td>
                            <td width="5%"></td>
                            <td>
                                <asp:DropDownList ID="cboPassTypeNewBooking" cssclass="ms-popup" Width="210px" runat="server" DataTextField="CorpPassNm" DataValueField="CorpPassId" OnSelectedIndexChanged="cboPassTypeNewBooking_SelectedIndexChanged" AutoPostBack="true" Enabled="false"></asp:DropDownList>
                            </td>
                            <td></td>
                        </tr>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                        <ContentTemplate>
                        <tr>
                            <td width="32%" align="right"><strong>Staff Email ID</strong></td>
                            <td width="5%"></td>
                            <td>
                             
                                SMUSTF\&nbsp;<asp:TextBox ID="txtStaffEmailID" cssclass="ms-popup" runat="server" 
                                    Width="155px" ></asp:TextBox><asp:AutoCompleteExtender ID="aceStaffEmailID"
                                        runat="server" ServiceMethod="SuggestStaffEmailID"
                                TargetControlID="txtStaffEmailID" UseContextKey="True" MinimumPrefixLength="3">
                                    </asp:AutoCompleteExtender>
                                <asp:RequiredFieldValidator ID="rfvStaffEmailID" runat="server"  EnableClientScript="true" Display="None" ControlToValidate="txtStaffEmailID" ErrorMessage="Please enter Staff Email ID" ValidationGroup="valGrpNewBooking"></asp:RequiredFieldValidator> 
                                
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td width="32%" align="right"><strong>Staff Name</strong></td>
                            <td width="5%">
                            </td>
                            <td>
                                <asp:TextBox ID="txtStaffName" cssclass="ms-popup" runat="server" 
                                    Width="204px" ></asp:TextBox><asp:AutoCompleteExtender ID="aceStaffName"
                                        runat="server"  ServiceMethod="SuggestStaffName"
                                TargetControlID="txtStaffName" UseContextKey="True" MinimumPrefixLength="3">
                                    </asp:AutoCompleteExtender>
                                    <asp:RequiredFieldValidator ID="rfvStaffName" runat="server"  EnableClientScript="true" Display="None" ControlToValidate="txtStaffName" ErrorMessage="Please enter Staff Name" ValidationGroup="valGrpNewBooking"></asp:RequiredFieldValidator> 
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td width="32%" align="right"><strong>Staff Dept</strong></td>
                            <td width="5%">
                            </td>
                            <td>
                                <asp:Label ID="lblStaffDept" runat="server" Text=""></asp:Label>
                            </td>
                            <td></td>
                        </tr>
                        
                        <tr>
                            <td align="right"><strong>Visit Date</strong></td>
                            <td></td>
                            <td>
                                <asp:TextBox ID="txtBookingDt" cssclass="ms-popup" Width="70px" runat="server"></asp:TextBox>
                                <asp:ImageButton ID="imgBtnBookingDt" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" />
                                <asp:CalendarExtender ID="calExtBookingDt" Format="dd-MMM-yyyy" TargetControlID="txtBookingDt" PopupButtonID="imgBtnBookingDt" runat="server"></asp:CalendarExtender>
                                <asp:RequiredFieldValidator ID="rfvBookingDt" EnableClientScript="true" runat="server" ValidationGroup="valGrpNewBooking" Display="none" ControlToValidate="txtBookingDt" ErrorMessage="Please enter your Visit Date"></asp:RequiredFieldValidator>
                            </td>
                            <td></td>
                        </tr>
                        </ContentTemplate>
                        </asp:UpdatePanel>
                        <tr>
                            <td align="right"><strong>No. of Pass</strong></td>
                            <td></td>
                            <td>
                                <asp:DropDownList ID="cboTotalAvail" cssclass="ms-popup" Width="210px" runat="server"></asp:DropDownList>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td align="right"><strong>Contact No</strong></td>
                            <td></td>
                            <td><asp:TextBox ID="txtContactNo" cssclass="ms-popup" MaxLength="8" Width="204px" runat="server" />
                            <asp:RequiredFieldValidator ID="rfvContactNo" EnableClientScript="true" runat="server" ValidationGroup="valGrpNewBooking" Display="none" ControlToValidate="txtContactNo" ErrorMessage="Please enter your Contact No"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="regExpressValContactNo" EnableClientScript="true" runat="server" Display="None" ControlToValidate="txtContactNo" ValidationExpression="^[89]\d{7}$" ValidationGroup="valGrpNewBooking" ErrorMessage="Please enter a valid Singapore mobile no (starting with 8 or 9)"></asp:RegularExpressionValidator>
                            </td>
                            <td></td>
                        </tr>
                    </table>
                    
                </div>
            <div class="winFooter">
                <div class="RightButtons">
                     <asp:LinkButton ID="lnkBtnNewBooking" runat="server" style="display:none" Text="ViewAlert"></asp:LinkButton>
                     <asp:LinkButton cssclass="buttonDiv positive" ID="btnNewBooking" ValidationGroup="valGrpNewBooking" OnClick="btnNewBooking_Click" runat="server">Submit Booking</asp:LinkButton>
                     <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelNewBooking" runat="server">Close</asp:LinkButton>
                </div>
            </div>    
        </div>
        </div>
         
      </ContentTemplate>
    </asp:UpdatePanel> 
  <%}else{%>
    <asp:Label ID="lblMessage" runat="server"></asp:Label>
  <%} %>
  </div>
  </form>

<script language="javascript" type="text/javascript" >
    function GetStaffByEmailID() {
        var txtStaffEmailID = document.getElementById('<%= txtStaffEmailID.ClientID %>');
        GetStaff(txtStaffEmailID.value.replace("<%= STAFF_DOMAIN_PREFIX %>\", ""),"");
    }
    function GetStaffByName() {
        var txtStaffName = document.getElementById('<%= txtStaffName.ClientID %>');
        GetStaff("", txtStaffName.value);
    }
    function GetStaff(StaffEmailID, StaffName) {
        var txtStaffEmailID = document.getElementById('<%= txtStaffEmailID.ClientID %>');
        var txtStaffName = document.getElementById('<%= txtStaffName.ClientID %>');
        var lblStaffDept = document.getElementById('<%= lblStaffDept.ClientID %>');
        var txtContactNo = document.getElementById('<%= txtContactNo.ClientID %>');
        var sessKey = '<%= CorporatePassBooking.Utility.GetSessionRandomKey() %>';
        //alert(StaffEmailID +','+StaffName);
        jQuery.ajax({
            url: 'AdmBookPass.aspx/GetStaff',
            type: "POST",
            data: "{'StaffEmailID':'" + StaffEmailID + "','StaffName':'" + StaffName + "','sessionKey':'" + sessKey + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            async: "false",
            success: function(data) {
                if (data.d.length > 3) {
                    txtStaffEmailID.value = data.d[0];
                    txtStaffName.value = data.d[1];
                    lblStaffDept.innerHTML = data.d[2];
                    txtContactNo.value = data.d[3];
                }
                else {
                    alert('Error calling service to retrieve staff detail. Please contact Helpdesk.');
                }
            },
            error: function() {
                alert('Failed to retrieve staff detail. Please check ID or Name and re-key again.');
            }
        });
    }
    
    function SetContextKey_aceStaffEmailID() {
        $find('<%= aceStaffEmailID.ClientID %>').set_contextKey("<%= CorporatePassBooking.Utility.GetSessionRandomKey() %>");
    }
    function SetContextKey_aceStaffName() {
        $find('<%= aceStaffName.ClientID %>').set_contextKey("<%= CorporatePassBooking.Utility.GetSessionRandomKey() %>");
    }
       
</script>
</body>
</html>