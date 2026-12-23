<%@ Page Language="VB" AutoEventWireup="false" CodeFile="rslockdetials.aspx.vb" Inherits="BASS.Run_RS_rslockdetials" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">

<html xmlns="http://www.w3.org/1999/xhtml" >
    
         <!-- Include virtual="js/global.js" -->
<head runat="server">
    <LINK id="LINK1" href="../../Css/Styles.css" type="text/css"  runat=server rel="stylesheet" />
    
    <script language="javascript">
        ///////////////////////////////////////////////////////////////////
        function GetHistoicalRunDate() {
            
            var mytxtDate = new Date()
            var txtDate = document.getElementById('<%=rundate.ClientID%>').value
            var txtValue = txtDate.split('/')
            mytxtDate.setFullYear(txtValue[2], (txtValue[1] - 1), txtValue[0])
            //alert(mytxtDate);

            var mytxtDate1 = new Date()
            var txtDate1 = document.getElementById('<%=TxtEndDate.ClientID%>').value
            var txtValue1 = txtDate1.split('/')
            mytxtDate1.setFullYear(txtValue1[2], (txtValue1[1] - 1), txtValue1[0])
            //alert(mytxtDate1);

            //var txtrundateDate=eval("ctl00_CPH2_txtrundate").value;
            //alert(txtrundateDate);
//            var txtstartdateDate = document.getElementById('<%=rundate.ClientID%>')
//            //alert(txtstartdateDate.value);
//            txtstartdateDate.value = txtDate;
            

            if (Date.parse(mytxtDate) > Date.parse(mytxtDate1)) {
                var rundate = document.getElementById('<%=TxtEndDate.ClientID%>')
                alert("From Date can not be less then To Date ");
                rundate.focus();
                return false;
            }
            
        }
        ///////////////////////////////////////////////////////////////////
    </script>
</head>
<body topmargin=0 leftmargin=0 rightmargin=0 bottommargin=0>
    <form id="form1" runat="server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
                <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td>
                                <asp:Image runat="server" ID="imglogo" Height="58" Width="80" />
                            </td>
                            <td width="100%">
                                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                    <tr>
                                        <td width="100%" align="center">
                                            <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tr>
                                                    <td width="70%">
                                                        &nbsp;</td>
                                                    <td>
                                                        <a href="#" runat="server" id="athelp" title="Help">Help</a></td>
                                                    <td>
                                                        <a href="#" title="Contact" runat="server" id="atcontact">Contact</a></td>
                                                    <td>
                                                        <a href="../../logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a></td>
                                                    <td class="li">
                                                        <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                        </b>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        <tr>
            <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                 <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Security<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Lock Access<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Get Last Combination</font> 
            </td>
        </tr>
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="../../images/0x0.gif" border="0" height="0"></td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            From Date</td>
                            <td class="smlheading" valign="top" width="20%">
                            To Date</td>
                            <td class="smlheading" valign="top" width="20%">
                            Atm Number</td>
                            <td class="smlheading" valign="top" width="10%">
                            Run No</td>
                            <td class="smlheading" valign="top" width="8%">
                            Day </td>
                            <td class="smlheading" valign="top" width="8%">
                            Route  </td>
                            <td class="smlheading" valign="top" width="8%">
                            Shift </td>
                        <td class="smlheading" valign="top" width="10%">
                            Branch</td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                            <asp:Label ID="lblinterface" runat="server" Visible="False"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:TextBox ID="rundate" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
                        </td>
                        
                        <td valign="top">
                            <%--<asp:TextBox ID="TxtrundateEnd" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>--%>
                            <asp:TextBox ID="TxtEndDate" Width="75%" runat="server" CssClass="fr2" ></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revedtend" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="TxtEndDate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None">
                            </asp:RegularExpressionValidator>
                            <%--<asp:CompareValidator ID="CompareValidator1"   runat="server" ControlToValidate="rundate" CssClass="normalTextSmaller"
                            ControlToCompare="TxtEndDate" Display="None"  ErrorMessage="From date should not be greater then To Date" 
                            Operator="LessThanEqual" Type="Date"  />--%>

                        </td>
                        
                          <td valign="top">
                            <asp:TextBox ID="TxtAtmNo" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox>                          
                           
                        </td>
                        
                        <td valign="top">
                            <asp:TextBox ID="txtrunno" Width="75%" runat="server" CssClass="fr2">
                            </asp:TextBox></td>
                            <td valign="top">
                            <asp:TextBox ID="txtday" runat="server" CssClass="fr2" Width=40px ></asp:TextBox></td>
                            <td valign="top">
                            <asp:TextBox ID="txtroute" runat="server" CssClass="fr2" Width=40px></asp:TextBox></td>
                            <td valign="top">
                            <asp:TextBox ID="txtshift" runat="server" CssClass="fr2" Width=40px></asp:TextBox></td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                    </tr>
                </table>
            </td>
            <tr>
                <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                    <img src="../../images/0x0.gif" border="0" height="1"></td>
            </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="../../images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
            <%--<asp:DataGrid ID="dgatm" runat="server"></asp:DataGrid>--%>
                <asp:DataGrid ID="dgatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"  
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff"
                    AllowPaging="True" PageSize="25">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                       
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>    
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label1"  Font-Size="X-Small" runat="server" Text="Branch" Visible="True" />--%>
                                    <asp:LinkButton ID="lbBranch" runat="server" Text='Branch'  CommandArgument="branchname"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibvBranch" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="branchname" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblBranch"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.branchname"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="8%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label2"  Font-Size="X-Small" runat="server" Text="Run Date" Visible="True" />--%>
                                    <asp:LinkButton ID="lbRundate" runat="server" Text='Run Date'  CommandArgument="rundate"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%# GetDate(DataBinder.Eval(Container, "DataItem.rundate"))%>'
                                    Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label3"  Font-Size="X-Small" runat="server" Text="Run No" Visible="True" />--%>
                                    <asp:LinkButton ID="lbRunNo" runat="server" Text='Run No'  CommandArgument="runno"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblRunNo"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.runno"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="7%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label4"  Font-Size="X-Small" runat="server" Text="Atm No" Visible="True" />--%>
                                    <asp:LinkButton ID="lbAtmNo" runat="server" Text='Atm No'  CommandArgument="atmnumber"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblAtmNo"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.atmnumber"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="12%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label5"  Font-Size="X-Small" runat="server" Text="Atm Officer" Visible="True" />--%>
                                    <asp:LinkButton ID="lbAtmOff" runat="server" Text='Atm Officer'  CommandArgument="atmOfficer"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="AtmOff"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.atmOfficer"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="5%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label6"  Font-Size="X-Small" runat="server" Text="Status" Visible="True" />--%>
                                    <asp:LinkButton ID="lblockstatus" runat="server" Text='Status'  CommandArgument="lockstatus"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblLock"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.lockstatus"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label7"  Font-Size="X-Small" runat="server" Text="Pin 1" Visible="True" />--%>
                                    <asp:LinkButton ID="lbpin1" runat="server" Text='Pin 1'  CommandArgument="pin1"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin1"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin1"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label8"  Font-Size="X-Small" runat="server" Text="Pin 2" Visible="True" />--%>
                                    <asp:LinkButton ID="lbpin2" runat="server" Text='Pin 2'  CommandArgument="pin2"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin2"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin2"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label9"  Font-Size="X-Small" runat="server" Text="Pin 3" Visible="True" />--%>
                                    <asp:LinkButton ID="lbpin3" runat="server" Text='Pin 3'  CommandArgument="pin3"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin3"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin3"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label10"  Font-Size="X-Small" runat="server" Text="Pin 4" Visible="True" />--%>
                                    <asp:LinkButton ID="lbpin4" runat="server" Text='Pin 4'  CommandArgument="pin4"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblpin4"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.pin4"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label11"  Font-Size="X-Small" runat="server" Text="Close Seal" Visible="True" />--%>
                                    <asp:LinkButton ID="lbcloseseal" runat="server" Text='Close Seal'  CommandArgument="closeseal"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblCloseal"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.closeseal"))%>' Visible="True" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="3%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="3%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label12"  Font-Size="X-Small" runat="server" Text="Audit Count" Visible="True" />--%>
                                    <asp:LinkButton ID="lbauditcount" runat="server" Text='Audit Count'  CommandArgument="auditcount"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblAuditCount"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.auditcount"))%>' Visible="True" />
                                <asp:Label ID="Lbllocktypecode"   Visible ="false" CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.locktypecode"))%>' />
                                <%--<asp:Label ID="Lblisbackupkey"  Visible ="false"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.isbackupkey"))%>'  />--%>                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                       <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label13"  Font-Size="X-Small" runat="server" Text="Open From" Visible="True" />--%>
                                    <asp:LinkButton ID="lbOpenInterface" runat="server" Text='Open From'  CommandArgument="OpenInterface"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblOpenIn"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.OpenInterface"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="6%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label14"  Font-Size="X-Small" runat="server" Text="Close From" Visible="True" />--%>
                                    <asp:LinkButton ID="lbCloseInterface" runat="server" Text='Close From'  CommandArgument="CloseInterface"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblCloseIn"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.CloseInterface"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="12%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label16"  Font-Size="X-Small" runat="server" Text="Dispature" Visible="True" />--%>
                                    <asp:LinkButton ID="lbDispature" runat="server" Text='Dispatcher'  CommandArgument="dispatchername"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblDepID"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.dispatchername"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="15%" CssClass="grid-first-item" VerticalAlign="Top">
                            </ItemStyle>
                            <HeaderTemplate>
                                    <%--<asp:Label ID="Label15"  Font-Size="X-Small" runat="server" Text="Date and Time " Visible="True" />--%>
                                    <asp:LinkButton ID="lbtransactiondatetime" runat="server" Text='Date and Time'  CommandArgument="transactiondatetime"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="LblPosted"  CssClass="normalTextSmaller" runat="server" Text='<%# (DataBinder.Eval(Container, "DataItem.transactiondatetime"))%>' Visible="True" />                                                               
                            </ItemTemplate>
                        </asp:TemplateColumn>                                      
                                                                                                 
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" width="100%">
                <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2" width="100%">
                <!--#Include virtual="../../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>
    
    
    <table >
										<tr>
											
											<td  valign=top align=left>
												<DIV ID="divmh" STYLE="
													WIDTH:15px; 
													xHEIGHT:15px; 
													BACKGROUND-COLOR:Brown; 
													layer-background-color:red">
												</DIV>&nbsp;
											</td>
												
											<td  valign= top align=left>
													<span class="normalTextSmaller">MH Lock</span>
											</td>
											<td  valign=bottom  align=left>
												<DIV ID="divsng" STYLE="
													WIDTH:15px; 
													HEIGHT:15px; 
													BACKGROUND-COLOR:Blue; 
													layer-background-color:red">
												</DIV>&nbsp;
											</td>
												
											<td  valign= top align=left>
													<span class="normalTextSmaller">S & G Lock</span>
											</td>
											
											</tr>
										</table>
    </form>
</body>
</html>
