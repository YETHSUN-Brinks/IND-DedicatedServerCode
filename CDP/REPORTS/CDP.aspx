<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CDP.aspx.vb" Inherits="REPORTS_CDP"  MasterPageFile="~/MPBASSMain.master" %>
<%--<%@ Register assembly="System.Web.DataVisualization, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>--%>
<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
     &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Reports<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Stop Take Over Report&nbsp;</font></font> 

    <script language="javascript" type="text/javascript">
// <!CDATA[

      
// ]]>
    </script>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">CDP Summary Report </asp:Label></td>
        </tr>

        <tr>
           <%-- <td style="width: 101%" >     &nbsp;</td>--%>
           <td class="tableHeaderText" align="left"  colspan="2">
            <table>
                <tr>
                    <td valign="top" align="left" width="10%">
                        <span class="normalTextSmallerBold">Date of Pickup<font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" width="30%">
                        <asp:TextBox ID="txtdate" runat="server" CssClass="fr2" Width="100" MaxLength="50"></asp:TextBox>dd/mm/yyyy
                        <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtdate">
                         </asp:RequiredFieldValidator>
                         <asp:RegularExpressionValidator
                                ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                ErrorMessage="Please enter proper start date Ex. 01/02/2005" ControlToValidate="txtdate"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))">
                         </asp:RegularExpressionValidator>
                    </td>
                    <td>
                          <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="~/Images/search1.gif"
                            AlternateText="Search" AccessKey="s" ></asp:ImageButton>
                    </td>
                </tr>
            </table>
            </td>
        </tr>
        <tr>
            <th style="width: 101%" >
               CDP 
                <asp:Label ID="lblip" runat=server></asp:Label>
                
            </th>
        </tr>        
        
        <tr>
            <td align="left" valign="top" class="grid-header" bgcolor="#117fc0" 
                style="width: 101%">
                <asp:Label ID="Label1" ForeColor="white" Text="Pick up statistic" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <br />
            </td>
        </tr>
        <tr> 
            <td valign="top" align="left" width="10%">
                        <span class="normalTextSmallerBold">Total PickUp<font color="red"><b> : </b></font></span>
                        <asp:label class="normalTextBigBold" id="lbltotalpickup" 
                            Font-Underline="True" runat=server Font-Names="Arial Black" ForeColor="#0066FF"></asp:label>
                          
                        <span class="normalTextSmallerBold"> &nbsp;&nbsp; Completed Pick up <font color="red"><b> : </b></font></span>
                        <asp:label class="normalTextBigBold" id="lblpickupcompleted" 
                            Font-Underline="True" runat=server Font-Names="Arial Black" ForeColor="#0066FF"></asp:label>
                        
                        <span class="normalTextSmallerBold"> &nbsp;&nbsp; Pending Pick up<font color="red"><b> : </b></font></span>
                        <asp:label class="normalTextBigBold" id="lblPendingPickUp" runat=server 
                            Font-Underline="True" Font-Names="Arial Black" ForeColor="#0066FF"></asp:label>
                        
                        <span class="normalTextSmallerBold"> &nbsp;&nbsp; Pick up Amount<font color="red"><b> : </b></font></span>
                        <asp:label class="normalTextBigBold" id="lblPickUpAmount" runat=server 
                            Font-Underline="True" Font-Names="Arial Black" ForeColor="#0066FF"></asp:label>
            </td>   
            
        </tr>
         <tr>
            <td>
                <br />
            </td>
        </tr>
         <tr>
            <td>
               <table cellspacing="2" cellpadding="3" width="100%" border="0">
                  <td valign="top" align="left" width="25%"><asp:Label class="normalTextSmallerbold" ID="Label2" runat="server">View pick up detail by</asp:Label></td>
                   <td valign="top" bgcolor="#eeeeee">
                            <asp:RadioButtonList CssClass="normalTextSmallerBold" runat="server" ID="rblReportList"
                                RepeatDirection="Vertical">
                                <asp:ListItem Value="1" Text="All Pick up"></asp:ListItem>
                                <asp:ListItem Selected="True" Value="2" Text="Completed Pick up"></asp:ListItem>
                                <asp:ListItem Value="3" Text="Pending Pick up"></asp:ListItem>
                            </asp:RadioButtonList>
                    </td> 
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px" onclick="return lbsubmit_onclick()">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
       
        </table>
</asp:Content>