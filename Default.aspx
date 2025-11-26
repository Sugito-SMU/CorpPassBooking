<%@ Page Language="C#" AutoEventWireup="true"  EnableEventValidation="false"  CodeBehind="Default.aspx.cs" Inherits="CorporatePassBooking._Default" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <META HTTP-EQUIV="pragma" CONTENT="no-cache" />
    <title></title>
    <link type="text/css" rel="stylesheet" href="Styles.css?i=5" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js" type="text/javascript"></script>
    <script src="jquery.livequery.js" type="text/javascript"></script>
    <script src="jquery.js" type="text/javascript"></script>
    <script src="jquery.bubblepopup.v2.3.1.min.js" type="text/javascript"></script>
    <script type="text/javascript"> 
<!--
        function pageLoad() {
            $(document).ready(function() {
                document.getElementById('divScrollInner').style.height = (screen.availHeight - '480') + 'px';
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
                <tr><td><img src="Images/corporatebooking.jpg" width="800" ></img></td></tr>
                <tr align="left">
                    <td class="ms-toolbar" align="left" nowrap="true">
                        <table border="0" class="ms-toolbar-table">
                            <tr>
                                <td>&nbsp;Filter By&nbsp;<asp:DropDownList ID="cboPassTypeFilter" DataTextField="CorpPassNm" DataValueField="CorpPassId" runat="server" OnSelectedIndexChanged="cboPassTypeFilter_SelectedIndexChanged" AutoPostBack="true"/></td>
                                <td> &nbsp;
                                 <asp:HyperLink ID="hypLinkInfo" cssclass="ms-toolbar" NavigateUrl="https://inet.smu.edu.sg/sites/hrfa/Pages/Benefits_Engagement/Common/Corporate-Pass.aspx?col=admin" runat="server"  Text="Info" Target="_blank" />
                              
                               <%-- <asp:LinkButton ID="lnkBtnViewInfo" cssclass="ms-toolbar" runat="server" Text="Info" />--%>                             
                                </td>                                   
                                <td>|</td>
                                <td>&nbsp;
                               <asp:HyperLink ID="hypLinkViewTerms" cssclass="ms-toolbar" NavigateUrl="https://inet.smu.edu.sg/sites/hrfa/Documents/Benefits_Engagement/Common/Corporate%20Pass/Corporate%20Pass%20Terms%20and%20Conditions.pdf" runat="server"  Text="Terms & Conditions" Target="_blank" /></td>
                               <%--<asp:LinkButton ID="lnkBtnViewTerms" cssclass="ms-toolbar" runat="server" Text="Terms & Conditions" /></td>--%>
                                <td>|</td>                                
                                <td>&nbsp;<asp:LinkButton ID="lnkBtnMyBooking" cssclass="ms-toolbar" runat="server" Text="My Booking" />
                                </td>
                                 <td>|</td>
                                 <td>
                                  &nbsp;
                                 <asp:HyperLink ID="HyperLink1" cssclass="ms-toolbar" NavigateUrl="https://forms.office.com/Pages/ResponsePage.aspx?id=ynmKyZpakUeiQ_Bq_WdGTQM5ejXB92lNgTD1zRHB6WBUNTdRTUdVTDFHT1NNSEJFVlVDREdRQllONSQlQCN0PWcu&wdLOR=cBE850779-31AE-4BAD-9752-1A675FADF483" runat="server"  Text="Wait List" Target="_blank" />                                
                             
                               <%-- <asp:LinkButton ID="lnkBtnViewInfo" cssclass="ms-toolbar" runat="server" Text="Info" />--%>                             
                                </td>                                  
                                <div id="AdminToolbar_Div_DisplayStyle" style="display:<%=AdminToolbar_Div_DisplayStyle%>">
                                <td>|</td>
                                <td>&nbsp;
                                    <a id="GoToAdmin" href="AdmBookPass.aspx" target="_self"  class="ms-toolbar">Administrator</a>
                                </td>
                                </div>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
            <table width="800px" cellpadding="0" cellspacing="0" border="0">
                <tr>
                    <td valign="top" nowrap>
                                
                        <table id="tblCalNavigator" style="width: 800px;">
                            <tr>
                                <td class="ms-titlearea" align="left" style="width: 270px"><asp:LinkButton CssClass="ms-sitemapdirectional" ID="lnkBtnPrevMonth" runat="server" OnClick="lnkBtnPrevMonth_Click" /></td>
                                <td class="ms-titlearea" align="center" style="width: 270px"><asp:LinkButton CssClass="ms-sitemapdirectional" ID="lnkBtnCurrMonth" runat="server" OnClick="lnkBtnCurrMonth_Click" /></td>
                                <td class="ms-titlearea" align="right"><asp:LinkButton CssClass="ms-sitemapdirectional" ID="lnkBtnNextMonth" runat="server" OnClick="lnkBtnNextMonth_Click" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>

            <table id="tblCalendar" runat="server" border="0" width="800px" cellpadding="0" cellspacing="0">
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
                <%--<asp:Label ID="lblBookingPeriod" runat="server" style="color:#3966bf;font-family:tahoma;font-size:10pt">
                </asp:Label>--%>                
                <asp:Label ID="lblPassEntitle" runat="server" style="color:red;font-family:tahoma;font-size:10pt;">
                </asp:Label>
                <br>
             <%--  <asp:Label ID="lblFootnoteEPass" runat="server" Visible="false" style="color:red;font-family:tahoma;font-size:10pt;">                 
                </asp:Label>--%>
                <%--<asp:Label ID="lblFootnotePhyPass" runat="server" Visible="false" style="color:red;font-family:tahoma;font-size:10pt;">
                  Type of Pass: Physical Pass
                </asp:Label> --%>
               <%-- <br /> --%>              
                <asp:Label ID="lblPassNoOfPass" runat="server" style="color:red;font-family:tahoma;font-size:10pt;">
                             
                </asp:Label>
                <br />
                <asp:Label ID="lblOperation" runat="server" style="color:red;font-family:tahoma;font-size:10pt;">                             
                </asp:Label>                
                <br />
                <asp:Label ID="lblNote" runat="server" style="color:red;font-family:tahoma;font-size:10pt;">                             
                </asp:Label>                
                <br />
                <br />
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
        
     <%--  <asp:ModalPopupExtender ID="ModalPopupExtViewInfo" runat="server" 
            TargetControlID="lnkBtnViewInfo"
            PopupControlID="divViewInfo" 
            BackgroundCssClass="popUpStyle" 
            DropShadow="true"
            PopupDragHandleControlID="panelDragHandle"
            cancelcontrolid="btnCancelViewInfo" 
        />--%>
        
      <div id="divViewInfo" style="display:none;">
            <div class="WinBorder" style="width: 815px;">
                <div class="WinHeader">
                    <div class="winHeaderInner"><h2>&nbsp;&nbsp;Corporate Pass Information</h2></div>
                </div>
                <div id="divScrollInner" class="winHeaderInner" style="overflow:auto">
                <table class="ms-popup"><tr><td><asp:Label ID="lblViewInfo" runat="server" Text=""></asp:Label></td></tr></table>
                </div>
                <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelViewInfo" runat="server">Close</asp:LinkButton>
                    </div>
                </div> 
            </div>
        </div>
        
      <%--  <asp:ModalPopupExtender ID="ModalPopupExtViewTerms" runat="server" 
            TargetControlID="lnkBtnViewTerms"
            PopupControlID="divViewTerms" 
            BackgroundCssClass="popUpStyle" 
            DropShadow="true"
            PopupDragHandleControlID="panelDragHandle"
            cancelcontrolid="btnCancelViewTerms" 
        />--%>
        
        <div id="divViewTerms" style="display:none;">
            <div class="WinBorder" style="width: 815px;">
                <div class="WinHeader">
                    <div class="winHeaderInner"><h2>&nbsp;&nbsp;Terms & Conditions for Corporate Pass Bookings</h2></div>
                </div>
                <div class="winHeaderInner">
                <table class="ms-popup">
                    <tr>
                        <td>
                            <ol type="1" start="1">
                                <li>All bookings/cancellations are to be made at least <b>5 working days in advance</b>.</li>
                                <li>Upon successful booking, a confirmation e-mail will be sent to the employee's SMU email account.</li>  
                                <li>Each employee is entitled to hold <b>no more than 1 type of corporate pass</b> at any time.</li>
                                <li>Each employee is entitled <b>up to 12 times</b> of successful bookings per calendar year.</li>
                                <li>System only allows <b>1 booking</b> per employee <b>per day</b>.</li>
                                <li>No phone/walk-in and late booking requests will be accepted by Office of Human Resources & Faculty Administration (OHRFA).</li>  
                                <li>The usage of the corporate passes is subject to the terms and conditions of the various places of interest and do not include free parking.</li> 
                            </ol>
                            <span style="font-size: 10pt; font-weight: bold; font-style: italic;">Issuance of Physical Passes</span> 
                            <br><span style="font-size: 9pt; font-weight: bold; font-style: italic;color:red">( applicable to Gardens by the Bay & Singapore Discovery Centre )</span>
                            <br>
                            <ol type="1" start="8">
                                <li>Each pass can be loaned for a maximum of 3 working days, including the day of collection in the afternoon (3pm - 4pm) and the day of returning in the morning (by 11am). 
                                <li>For usage of physical passes on a Saturday or Sunday, employees are to collect the physical passes on working weekday (eg Friday) prior to weekend and return it on the next working weekday (eg Monday).  
                                <li>Should the date of collection fall on a Public Holiday, the employee will collect the physical pass on the working day before the Public Holiday. Should the date of return fall on a Public Holiday, the employee will return the physical pass on the next working day.  
                                <li>All employees are required to <b>adhere strictly</b> to the daily <b>collection and return timings</b>:<br> 
                                    Returning of physical pass: morning by 11am (Drop-off cabinet outside OHRFA)<br>
                                    Collection of physical pass: 3.00pm - 4.00pm (from Belinda Yeow/Yvonne Mok) 
                                <li>All physical passes are to <b>return</b> to OHRFA <b>promptly</b> according to <b>return date & time </b>. No negotiation for extending the return date as passes are to issue to the next batch of staff collecting them on the same day. <b>Failure to return</b> the passes by the stipulated dates without a valid reason <b>will not be allowed to book</b> for any passes for <b>a year</b>.
                                <li>In the event that an employee <b>loses</b> the physical pass,he/she will be required to <b>pay</b> for the <b>replacement cost</b> of the card <b>and</b> an <b>administrative charge of $20</b>.  
                            </ol>
                            <span style="font-size: 10pt; font-weight: bold; font-style: italic;">Issuance of Authorisation Letter with e-Passes</span> 
                            <br><span style="font-size: 9pt; font-weight: bold; font-style: italic;color:red">(applicable to Jurong Bird Park, Night Safari, Singapore Flyer, Singapore Science Centre and Singapore Zoo/River Safari)</span>
                            <br>
                            <ol type="1" start="14">
                                <li>All <b>letter of Authorisation with e-Passes</b> are to be <b>issued by OHRFA</b> authorized personnel only.   
                                <li>Letters will be sent to employees via their SMU email addresses prior the visit date.  
                                <li>Employees are <b>to check all info (name & Employee ID) stated in Authorisation Letter</b> are in order before using it. <b>OHRFA</b> is <b>not held responsible</b> should there be <b>inaccurate info or dispute on the day of visit</b> to the attraction. 
                                <li>Employees are to present <b>hardcopy</b> of the <b>Authorisation Letter together</b> with their <b>SMU Staff Pass for identification</b> on the day of visit. 
                                <li>Letter of Authorisation is <b>non-transferable</b> and entry to the attraction is strictly based on the employees' info & date of visit stated in the letter. 
                                <li>No change of visit date is allowed after Letter of Authorisation is issued to employee. 
                                <li>Employee found <b>abusing</b> the letter & e-Pass will be <b>blacklisted and banned from future bookings</b>.
                            </ol>
                        </td>
                    </tr>
                </table>
                </div>
                <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelViewTerms" runat="server">Close</asp:LinkButton>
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
                <div class="winHeaderInner"><h2>&nbsp;&nbsp;Create New Booking</h2></div>
            </div>
            <div class="winHeaderInner">
                <asp:ValidationSummary ID="valSummary" CssClass="errorMsg" runat="server"  ForeColor="White" DisplayMode="BulletList" ShowSummary="true" ValidationGroup="valGrpNewBooking" />
            
                    <table cellpadding="1" cellspacing="1" class="ms-popup">
                        <asp:RequiredFieldValidator ID="reqFieldValFrmDt" EnableClientScript="true" runat="server" ValidationGroup="valGrpNewBooking" Display="none" ControlToValidate="txtBookingDt" ErrorMessage="Please enter your Visit Date"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="reqFieldValContactNo" EnableClientScript="true" runat="server" ValidationGroup="valGrpNewBooking" Display="none" ControlToValidate="txtContactNo" ErrorMessage="Please enter your Contact No"></asp:RequiredFieldValidator>
                        <asp:CustomValidator ID="cusVal" EnableClientScript="true" runat="server" ValidationGroup="valGrpNewBooking" Display="none" OnServerValidate="CusValidation"></asp:CustomValidator>
                        <asp:RegularExpressionValidator ID="regExpressValContactNo" EnableClientScript="true" runat="server" Display="None" ControlToValidate="txtContactNo" ValidationExpression="^[89]\d{7}$" ValidationGroup="valGrpNewBooking" ErrorMessage="Please enter a valid Singapore mobile no (starting with 8 or 9)"></asp:RegularExpressionValidator>
                 
                        <tr>
                            <td width="32%" align="right"><strong>Corporate Pass</strong></td>
                            <td width="5%"></td>
                            <td>
                                <asp:DropDownList ID="cboPassTypeNewBooking" cssclass="ms-popup" Width="210px" runat="server" DataTextField="CorpPassNm" DataValueField="CorpPassId" OnSelectedIndexChanged="cboPassTypeNewBooking_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td align="right"><strong>Visit Date</strong></td>
                            <td></td>
                            <td>
                                <asp:TextBox ID="txtBookingDt" cssclass="ms-popup" Width="180px" runat="server"></asp:TextBox>
                                <asp:ImageButton ID="imgBtnBookingDt" ImageUrl="~/Images/Calendar_scheduleHS.png" runat="server" />
                                <asp:CalendarExtender ID="calExtBookingDt" Format="dd-MMM-yyyy" TargetControlID="txtBookingDt" PopupButtonID="imgBtnBookingDt" runat="server"></asp:CalendarExtender>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td align="right"><strong>No. of Pass</strong></td>
                            <td></td>
                            <td>
                                <asp:DropDownList ID="cboTotalAvail" cssclass="ms-popup" Width="210px" runat="server"></asp:DropDownList>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td align="right"><strong>Handphone</strong></td>
                            <td></td>
                            <td><asp:TextBox ID="txtContactNo" cssclass="ms-popup" MaxLength="8" Width="204px" runat="server" /></td>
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
         
        <asp:ModalPopupExtender ID="ModalPopupExtMyBooking" runat="server" 
        TargetControlID="lnkBtnMyBooking"
        PopupControlID="divMyBooking" 
        BackgroundCssClass="popUpStyle" 
        DropShadow="true"
        PopupDragHandleControlID="panelDragHandle"
        cancelcontrolid="btnCancelMyBooking" 
        />
       
        <div id="divMyBooking" style="display:none;">
        <div class="WinBorder"  style="left: 140px; top: 23px; width: 580px;">
            <div class="WinHeader">
                <div class="winHeaderInner"><h2>&nbsp;&nbsp;My Booking Page</h2></div>
            </div>
            <div class="winHeaderInner">
                <table class="ms-popup">
                <tr>
                <td width="1%"></td>
                <td>
                    <asp:Label ID="lblMyBooking" runat="server" Visible="false"></asp:Label>
                    <asp:GridView ID="grdvwCorporatePasses" AllowPaging="true" PageSize="10" AutoGenerateColumns="false" runat="server" OnPageIndexChanging="OnPageIndexChanging" OnRowCommand="OnRowCommand" OnRowDataBound="OnRowDataBound" DataKeyNames="CorpPassReqID"
                    BackColor="White" BorderColor="#CCCCCC" 
                    BorderStyle="None" BorderWidth="1px" CellPadding="3" Width="550px">
                    <RowStyle ForeColor="#000066" />
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#191970" HorizontalAlign="Left" Font-Bold="True" ForeColor="White" />  
                        <Columns>
                            <asp:BoundField DataField="CorpPassNm" HeaderText="Corporate Pass" />
                            <asp:BoundField DataField="LoanDt" DataFormatString="{0:dd-MMM-yyyy}" HeaderText="Visit Date" />
                            <asp:BoundField DataField="ReqNoPass" HeaderText="No of Pass" />
                            <asp:BoundField DataField="ReqTel" HeaderText="Contact No" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnDelete" Runat="server" CommandArgument='<%# Microsoft.Security.Application.AntiXss.GetSafeHtmlFragment(Eval("CorpPassReqID").ToString()) %>' OnClientClick="return confirm('Are you sure you want to cancel the booking?');" CommandName="DeleteCorporatePass">Cancel</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
                </table>
            </div>
            <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCancelMyBooking" runat="server">Close</asp:LinkButton>
                    </div>
            </div> 
         </div>
         </div> 
         
         
         
       <asp:ModalPopupExtender ID="ModalPopupExtenderCovid19" runat="server"
            TargetControlID="hdnCovid" 
            PopupControlID="divCovid19" 
            BackgroundCssClass="popUpStyle" 
            PopupDragHandleControlID="panelDragHandle"
            DropShadow="false"
            cancelcontrolid="btnCloseCovid19" 
        />
       <div id="divCovid19" style="display:none;">
            <div class="WinBorder" style="width: 510px;">
                <div class="WinHeader">
                    <div class="winHeaderInner"><h2>&nbsp;&nbsp;Important Notice</h2></div>
                </div>
                <div id="div2" class="winHeaderInner" style="overflow:auto">
                <table class="ms-popup"><tr><td>
                <p style="font-family:tahoma;">
                  <ul style="font-family:tahoma;font-size:11pt;">   
                   <li><b>HeadRock VR Membership:</b><br />
                      Kindly note that the last day of visit for HeadRock VR will be on <b>31 March 2024</b>.
                   </li>                        
                   <li><b>Entry to all attractions:</b><br />
                       Access to all attractions is facilitated via the ePass/Corporate Letter issued by HRFA.
                    </li>
                    <li><b>Entitlement:</b><br />
                      Each eligible staff is entitled to <b>22 visits per calendar year</b>. However, access is restricted to <b>2-3 visits per attraction per year</b>.  
                    </li>
                    <li><b>Booking Limit:</b><br />
                      Staff are permitted to <b>2 successful bookings per day</b>. This booking limit is not restricted to the visit date, meaning staff can book visits to 2 different attractions on the same visit date.   
                    </li>
                    <li><b>Wait List:</b><br />
                      In cases where the desired visit date is fully booked, <b>a wait list tab will be available for the current week’s visit request</b>. Passes will be allocated based on availability, and staff will be notified accordingly.
                    </li>                   
                  </ul>
                </p>                
                </td></tr></table>
                </div>
                <div class="winFooter">
                    <div class="RightButtonsGrid">
                         <asp:LinkButton cssclass="buttonDiv negative" ID="btnCloseCovid19" runat="server">Close</asp:LinkButton>
                    </div>
                </div> 
            </div>
        </div>
         <asp:HiddenField id="hdnCovid" runat="server" />
      </ContentTemplate>
    </asp:UpdatePanel>
  <%}else{%>
    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
  <%} %>
  </div>
  </form>
</body>
</html>