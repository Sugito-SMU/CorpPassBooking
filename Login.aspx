<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CorporatePassBooking.Login" %>

<!DOCTYPE html>
<%@ Import Namespace="System.Security.Claims" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link type="text/css" rel="stylesheet" href="Styles.css?i=1" />
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js" type="text/javascript"></script>
    <script src="jquery.livequery.js" type="text/javascript"></script>
    <script src="jquery.js" type="text/javascript"></script>
    <script src="jquery.bubblepopup.v2.3.1.min.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class ="mainUI">
              <table width="800px" cellpadding="0" cellspacing="0" border="0">
                <tr><td><img src="Images/corporatebooking.jpg" width="800" ></img></td></tr>


                </table>
                <br />
            <br />
          
               <table width="100%">
                        <tr>
                            <td align="center">
                                <asp:LinkButton cssclass="buttonDiv positive" ID="btnLogin" Style="position:absolute" runat="server" 
                                onclick="login_Click">Login</asp:LinkButton>
                                
                            </td>
                         
                        </tr>
           </table>
            <div>

                <asp:Label ID="lblName" runat="server"></asp:Label>
            </div>
            
        </div>
    </form>
</body>
</html>
