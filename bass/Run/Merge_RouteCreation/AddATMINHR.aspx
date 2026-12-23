<%@ Page Title="" Language="VB" AutoEventWireup="false" CodeFile="AddATMINHR.aspx.vb"
    Inherits="BASS.AddATMINHR" %>

<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />
  
<body topmargin="0" leftmargin="0" id="mybody" runat="server">
    <script language="javascript" type="text/javascript">

        var DEL_MSG = "Do You want to delete this record?";

        function getconfirm() {
            if (confirm(DEL_MSG) == true)
                return true;
            else
                return false;
        }


        function validation() {

            var Branch = document.getElementById('<%=ddlBranch.ClientID%>').value;
            var RunNo = document.getElementById('<%=ddlRunNo.ClientID %>').value;

            if (Branch == "0")
             {

                alert("Please select Branch");
                return false;
            }
            if (RunNo == "--Select--")
            {

                alert("Please select Runno");
                return false;
            }
            return true;
        }

        function SelectAll(chkVal, idVal, conName)
         {
            debugger;
            var conlength = conName.length;
            var frm = document.forms[0];
            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++)
             {
                 if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1)
                 {
                     if (chkVal == true)
                     {
                        frm.elements[i].checked = true;
                     }
                       else
                     {
                        frm.elements[i].checked = false;
                     }
                }

            }



        }


        function ComparePopup(gridName, value) {
           
            var myGrid = document.getElementById("<%= dgMagrationatm.ClientID %>");
            var oRows = myGrid.rows;
            var rawDataRows = new Array();
            var inps = myGrid.getElementsByTagName("input");

            var cell;
            var j = 0;
            for (var i = 0; i < oRows.length; i++) {
                var oRow = oRows[i];
                if (myGrid.rows(i).cells(0).children[0] != null && myGrid.rows(i).cells(0).children[0].checked == true) {
                    j = j + 1;
                    var index = myGrid.rows(i).cells(4).children[0].value;
                    if (index == "--Select--") {
                        alert("Please Select ATM Officer");
                        
                        return false;
                    }
                }
            }
            if (j == 0) {
                alert("Please Select Atleast 1 ATM");
                return false;
            }
            var Branch = document.getElementById('<%=ddlBranch.ClientID%>').value;
            var RunNo = document.getElementById('<%=ddlRunNo.ClientID %>').value;

            if (Branch == "0") {

                alert("Please select Branch");
                return false;
            }
            if (RunNo == "--Select--") {

                alert("Please select Runno");
                return false;
            }
            return true;

        }
        

	
    </script>
 
    <form id="form1" runat="server">
    
        <asp:ScriptManager runat="server">
        </asp:ScriptManager>
   <%-- <asp:UpdatePanel runat="server">
        <ContentTemplate> --%>
            <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
                <tr>
                    <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                        height="58">
                        <table cellspacing="0" cellpadding="0" border="0" width="100%">
                            <tr>
                                <td width="10%" valign="top">
                                    <asp:Image runat="server" ID="imglogo" />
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
                                                            &nbsp;
                                                        </td>
                                                        <td>
                                                            <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                        </td>
                                                        <td>
                                                            <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                        </td>
                                                        <td>
                                                            <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                        </td>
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
                    <td colspan="2" height="1" bgcolor="#0066cc">
                        <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
                    </td>
                </tr>
                <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td width="50%">
                            <%--    <BA:approveatm ID="approveatm1" Visible="true" runat="server" />--%>

                          
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Daily Run<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Daily Run Finalization</font>


                            </td>
                        </tr>
                    </table>
                </td>
            </table>
            <div>
                <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0"
                    runat="server">
                    <tr>
                        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                            <asp:Label ID="lbltitle" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="100%">
                            <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                <tr>
                                    <td valign="top" align="left" width="10%" style="padding-left: 60;">
                                      <%--  <span class="normalTextSmallerBold">Start Date </span>--%>
                                      <asp:Label ID="lblstartdate" runat="server"   Text="Start Date" Width="100px" ></asp:Label>

                                    </td>
                                    <td valign="top"   width="10%">
                                        <asp:TextBox  ID="txtrundate" runat="server" CssClass="fr2" Enabled="false" MaxLength="50"></asp:TextBox>
                                    </td>
                                    <td valign="top" align="center" width="10%" style="padding-left: 60;">
                                       <%-- <span class="normalTextSmallerBold">BRANCH </span>--%>
                                          <asp:Label ID="Label2" runat="server"   Text="Branch" Width="100px" ></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="20%">
                                        <span class="normalTextSmallerBold"></span>
                                        <asp:DropDownList ID="ddlBranch" runat="server" DataTextField="branchname" AutoPostBack="True"
                                            DataValueField="branchid" CausesValidation="false" CssClass="fr2">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top" align="center" width="10%" style="padding-left: 60;">
                                      <%--  <span class="normalTextSmallerBold">Run No </span>--%>
                                       <asp:Label ID="Label3" runat="server"   Text="Run No" Width="100px" ></asp:Label>
                                    </td>
                                    <td valign="top" align="left" width="20%">
                                        <span class="normalTextSmallerBold"></span>
                                        <asp:DropDownList ID="ddlRunNo" runat="server" AutoPostBack="True"  Enabled="false"    >
                                        </asp:DropDownList>
                                    </td>
                                    <td colspan=2></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                          
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <table cellspacing="2" cellpadding="0" width="100%" border="0">
                                <tr>
                                    <td class="smlheading" valign="top" width="15%">
                                        Billing Customer
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Customer
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Atm Id
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                        Cust Atm Number
                                    </td>
                                      <td class="smlheading" valign="top" width="15%">
                                    
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr4" DataTextField="billtocustomer"
                                            DataValueField="billtocustomerid" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlcustomer" runat="server" CssClass="fr4" DataValueField="customerid"
                                            DataTextField="customername" AutoPostBack="True">
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtatmid" runat="server" CssClass="fr4"></asp:TextBox>
                                    </td>
                                    <td valign="top">
                                        <asp:TextBox ID="txtCustatm" runat="server" CssClass="fr4"></asp:TextBox>
                                    </td>
                                    <td valign="top">
                                        <asp:CheckBox runat="server" ID="Chkindent" Text="Other Route " TextAlign="Left"  Font-Size="Smaller"  AutoPostBack="true"     />
                                    </td>
                                    <td valign="top">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" ImageUrl="../../images/search1.gif"
                                            AlternateText="Search"></asp:ImageButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="smlheading" valign="top" width="15%">
                                        <%--Run Type--%>
                                    </td>
                                    <td class="smlheading" valign="top" width="15%">
                                       <%-- Day No--%>
                                    </td>
                                     <td class="smlHeading" valign="top" width="15%" >
                                       Run No
                                    </td>
                                    
                                     <td class="smlHeading" valign="top" width="15%" >
                                      Machine Type
                                    </td>
                                    <td class="smlHeading" valign="top" width="20%" >
                                     
                                    </td>

                                </tr>
                                <tr>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlRunType" runat="server" CssClass="fr4" DataTextField="runtype"
                                            DataValueField="runtypeid" Visible="false"  >
                                        </asp:DropDownList>
                                    </td>
                                    <td valign="top">
                                        <asp:DropDownList ID="ddlDayNo" runat="server" CssClass="fr4" DataValueField="customerid"
                                            DataTextField="customername" AutoPostBack="true" Visible="false" >
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem>1</asp:ListItem>
                                            <asp:ListItem>2</asp:ListItem>
                                            <asp:ListItem>3</asp:ListItem>
                                            <asp:ListItem>4</asp:ListItem>
                                            <asp:ListItem>5</asp:ListItem>
                                            <asp:ListItem>6</asp:ListItem>
                                            <asp:ListItem>7</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>

                                   <td valign="top" >
                                    <asp:DropDownList ID="ddlDailyrun" runat="server" DataTextField="runno"
                                            DataValueField="masterrunid"  ></asp:DropDownList>
                                    
                                    </td>
                                   

                                     <td valign="top" >
                                    <asp:DropDownList ID="ddlmachinetype" runat="server" CssClass="fr2"   >
                                     <asp:ListItem Value="0" >--Select--</asp:ListItem>
                                     <asp:ListItem Value="1" >ATM</asp:ListItem>
                                     <asp:ListItem Value="5" >BNA</asp:ListItem>
                                     <asp:ListItem Value="6" >CRM</asp:ListItem>
                                    </asp:DropDownList>
                                    
                                    </td>

                                    <td valign="top" >
                                    <asp:RadioButtonList ID="RadioBtnIndent" runat="server" RepeatDirection="Horizontal" Font-Size="Smaller" >

                                            <asp:ListItem Value="1" Text="Indent Atm" Enabled="true" Selected="True" ></asp:ListItem>
                                            <asp:ListItem Value="0" Text="Non Indent Atm" Enabled="true"></asp:ListItem>
                                           
                                    </asp:RadioButtonList>
                                    
                                    
                                    </td>

                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="White" ID="lblbheader"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow"  ID="lbluploadedIndent1" Text="Uploaded Indent:"></asp:Label>
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow" ID="lbluploadedIndent"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                             <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow" ID="lblAssignIndent1" Text="Assign Indent:"></asp:Label>
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow" ID="lblAssignIndent"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow" ID="lblPendingIndent1" Text="Pending Indent:"></asp:Label>
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow" ID="lblPendingIndent"></asp:Label>

                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="10%">
                            <span class="smlheading">ATM Officer1 </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="ddlATMOfficer" runat="server" CssClass="fr4" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="false" >
                            </asp:DropDownList>
                            &nbsp;
                             <asp:Button runat="server" ID="btnApplytoAll" Width="200px"  Text="Apply To ALL For ATM Officer1" Enabled="true"  />
                          
                            <span class="smlheading">ATM Officer2 </span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="ddlATMOfficer2" runat="server" CssClass="fr4" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="false" >
                            </asp:DropDownList>
                            &nbsp;
                            <asp:Button runat="server" ID="btnApplytoAll2" Width ="200px" Text="Apply To All For ATM Officer2" Enabled ="true"  />

                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">

                           <%--  <asp:Label ID="Label00" Text="Add Atm in Hoilday Route" runat="server" Font-Size="Medium"
                                ForeColor="White"></asp:Label>--%>
                               

                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                            <div id="dvatm" style="overflow: auto; height: 200px">
                                <asp:DataGrid ID="dgMagrationatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="false" ShowHeader ="true" ShowHeaderWhenEmpty="true" onItemCommand="dgMagrationatm_ItemCommand" >
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <Columns>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="14px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="35px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAll" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatm');"
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="cbatm" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="180px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="180px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbbillcust" runat="server" Text='Billing Customer' CommandArgument="lbbillcust"
                                                    CommandName="billcustomername"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblbilltocust" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="180px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="180px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbcust" runat="server" Text='Customer' CommandArgument="ibcust"
                                                    CommandName="customername"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblcustname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbatmid" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                                    CommandName="atmnumber"></asp:LinkButton>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                                    Visible="True" />
                                                <asp:HiddenField ID="hndAtmid" Value='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'
                                                    runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible=false> 
                                            <HeaderStyle HorizontalAlign="left" Width="221px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="221px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbnatmsite" runat="server" Text='ATM Site' CommandArgument="lbatmsite"
                                                    CommandName="atmsite"></asp:LinkButton>
                                                <%--  <asp:ImageButton ID="lbatmsite" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbatmsite" CausesValidation="False" CommandName="atmsite"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmsite" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmsite")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn >
                                            <HeaderStyle HorizontalAlign="left" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate  >
                                                <asp:LinkButton ID="lnkAtmOfficer" runat="server" Text='ATM Officer1' CommandArgument="lbAtmOfficer" 
                                                    CommandName="routeno"></asp:LinkButton>
                                                <%--   <asp:ImageButton ID="imgAtmOfficer" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbAtmOfficer" CausesValidation="False" CommandName="AtmOfficer"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlgrdAtmOfficer" runat="server" Width="180px"  
                                                    DataTextField="employeenamewithlocktype" DataValueField="employeeid" 
                                                    AutoPostBack="false"  CommandName ="ddl1changed"   >
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn >
                                            <HeaderStyle HorizontalAlign="left" Width="150px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="150px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkAtmOfficer2" runat="server" Text='ATM Officer2' CommandArgument="lbAtmOfficer"
                                                    CommandName="routeno"></asp:LinkButton>
                                                <%--   <asp:ImageButton ID="imgAtmOfficer" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbRoute" CausesValidation="False" CommandName="routeno"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                               <%-- <asp:Label ID="lblRoute" CssClass="normalTextSmaller" runat="server" Visible="True" />--%>
                                                  <asp:DropDownList ID="ddlgrdAtmOfficer2"  Width="180px"  runat="server" 
                                                    DataTextField="employeenamewithlocktype" DataValueField="employeeid" 
                                                    AutoPostBack="false"  CommandName ="ddl2changed" >
                                                </asp:DropDownList>

                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkindAmt" runat="server" Text='Indent Amount' CommandArgument="ibindAmount"
                                                    CommandName="IndentAmount"></asp:LinkButton>
                                                <%--   <asp:ImageButton ID="imgindAmt" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibindAmount" CausesValidation="False" CommandName="IndentAmount"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblIndentAmount" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.requestedamount")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="True">
                                            <HeaderStyle HorizontalAlign="left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkServiceType" runat="server" Text='Service Type' CommandArgument="iservicetype"
                                                    CommandName="landmarkname"></asp:LinkButton>
                                                <%--  <asp:ImageButton ID="imgServiceType" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="iservicetype" CausesValidation="False" CommandName="ServiceType"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlServicetype" Width="120px" runat="server" DataTextField="servicetype"
                                                    DataValueField="servicetypeid">
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnklocktype" runat="server" Text='Lock Type' CommandArgument="ilocktype"
                                                    CommandName="locktype"></asp:LinkButton>
                                                <%--    <asp:ImageButton ID="imglocktype" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ilocktype" CausesValidation="False" CommandName="locktype"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>

                                           

                                            <ItemTemplate>
                                                <asp:Label ID="lbllocktype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                                    Visible="True" />


                                                    <asp:HiddenField ID="hndAtmoffid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.AtmOffId") %>' />
                                                    <asp:HiddenField ID="hndAtmoffid2" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.AtmOffId2") %>' />
                                                    <asp:HiddenField ID="Hdndailyrunatmids" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.dailyrunatmids") %>' />
                                                    <asp:HiddenField ID="Hdnisexistsinroute" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.isexistsinroute") %>' />
                                                    <asp:HiddenField ID="Hdnindentid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.indentid") %>' />
                                                    <asp:HiddenField ID="HdnMachinetype" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.stoptypeid") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>

                                         <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                         </HeaderStyle>
                                         <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                         </ItemStyle>
                                           <HeaderTemplate>
                                             <asp:LinkButton ID="lnkRunno" runat="server" Text='Run No' CommandName ="Runno" ></asp:LinkButton>
                                             
                                            </HeaderTemplate>

                                              <ItemTemplate>

                                                <asp:Label ID="lblRunno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                                    Visible="True" />

                                              </ItemTemplate>
                                        
                                        </asp:TemplateColumn>


                                    </Columns>
                                </asp:DataGrid></div>
                        </td>
                    </tr>
                    <tr>
                        <td width="100%" colspan="2">
                            <table cellspacing="1" cellpadding="1" width="100%">
                                <tr>
                                    <td valign="top" align="left" width="10%">
                                        <asp:Button ID="btnsubmit" runat="server" AccessKey="S" Text="Submit" OnClientClick="return ComparePopup()"
                                            Visible="false"></asp:Button>&nbsp;
                                            <%--<asp:Button ID="btnCancel" runat="server" AccessKey="S" Text="Back" 
                                            Visible="false"></asp:Button>&nbsp;&nbsp;--%>
                                        
                                    </td>
                                    <td valign="top" align="left" width="10%">
                                    </td>
                                    <td width="45%">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                        </td>
                    </tr>
                    <tr>
                        <td bgcolor="#0066cc" colspan="2" height="1">
                            <img height="1" src="../../images/0x0.gif" border="0">
                            <asp:Label ID="Label1" Text=" Atm List Belong to Hoilday Route" runat="server" Font-Size="Medium"
                                ForeColor="White"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                 <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow"  ID="Label4" Text="Total Count:"></asp:Label>
                            <asp:Label runat="server" Font-Size="Medium" ForeColor="Yellow" ID="lbltotalcount" ></asp:Label>


                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                           <%-- <div id="Div1">--%>
                               <div id="Div2" style="overflow: auto; height: 200px">
                                <asp:DataGrid ID="dgMagrationViewatm" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None" ShowHeaderWhenEmpty="true"
                                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                                    BorderColor="#ffffff" AllowPaging="False" >
                                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                    <Columns>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="Center" Width="40px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle CssClass="grid-edit-column" Width="40px"></ItemStyle>
                                            <ItemTemplate>
                                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'></asp:Label>
                                                <%-- <asp:HyperLink ID="hledit" runat="server" 
                                            ImageUrl="../../images/icon-pencil.gif" AccessKey="e"></asp:HyperLink>
                                        <img src="/images/0x0.gif" width="3" border="0">--%>
                                                <asp:ImageButton runat="server"  EnableViewState="true"  ImageUrl="../../images/icon-pencil.gif"   
                                                    AlternateText="Delete" CommandName="Edit" CausesValidation="False" ID="ImageButton1">
                                                </asp:ImageButton>
                                                <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../../images/icon-delete.gif"  
                                                    AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel">
                                                </asp:ImageButton>
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="20px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="20px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="CheckAllview" OnClick="javascript: return SelectAll(this.checked, this.id,'cbatmview');"
                                                    runat="server" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="cbatmview" runat="server" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="160px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="160px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbbillcustviewtest" runat="server" Text='Billing Customer' CommandArgument="lbbillcust"
                                                    CommandName="customername"></asp:LinkButton>
                                                <%--   <asp:ImageButton ID="ibbillingcustview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbbillcust" CausesValidation="False" CommandName="billcustomername"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblbilltocustomer" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.billtocustomer")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="160px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="160px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbcustview" runat="server" Text='Customer' CommandArgument="ibcust"
                                                    CommandName="customername"></asp:LinkButton>
                                                <%--        <asp:ImageButton ID="ibcustview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbcust" CausesValidation="False" CommandName="customername"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblcustview" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.customername")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="75px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="75px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbatmidview" runat="server" Text='Atm ID' CommandArgument="ibatmid"
                                                    CommandName="atmnumber"></asp:LinkButton>
                                                <%--   <asp:ImageButton ID="ibatmidview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbatmid" CausesValidation="False" CommandName="atmnumber"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmidview" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="false">
                                            <HeaderStyle HorizontalAlign="left" Width="221px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="221px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbnatmsiteview" runat="server" Text='ATM Site' CommandArgument="lbatmsite"
                                                    CommandName="atmsite"></asp:LinkButton>
                                                <%-- <asp:ImageButton ID="lbatmsiteview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbatmsite" CausesValidation="False" CommandName="atmsite"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblatmaddressview" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmsite")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="180px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="180px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbnatmoffview" runat="server" Text='ATM Officer1' CommandArgument="lbatmoff"
                                                    CommandName="atmsite"></asp:LinkButton>
                                                <%-- <asp:ImageButton ID="lbatmsiteview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbatmsite" CausesValidation="False" CommandName="atmsite"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lbloffview" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atofficer1name")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn >
                                            <HeaderStyle HorizontalAlign="left" Width="180px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="180px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lbnatmoffview2" runat="server" Text='ATM Officer2' CommandArgument="lbatmoff"
                                                    CommandName="routeno"></asp:LinkButton>
                                                <%-- <asp:ImageButton ID="imgAtmOfficerview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="lbAtmOfficer" CausesValidation="False" CommandName="AtmOfficer"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                               <%-- <asp:Label ID="lblAtmofficeview" runat="server"></asp:Label>--%>
                                                <asp:Label ID="lbloffview2" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atofficer2name")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="true">
                                            <HeaderStyle HorizontalAlign="left" Width="80px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="80px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkindAmtview" runat="server" Text='Indent Amount' CommandArgument="ibindAmount"
                                                    CommandName="locationname"></asp:LinkButton>
                                                <%--   <asp:ImageButton ID="imgindAmtview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ibindAmount" CausesValidation="False" CommandName="IndentAmount"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblIndentAmountview" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.indentamount")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn Visible="True">
                                            <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnkServiceTypeview" runat="server" Text='Service Type' CommandArgument="iservicetype"
                                                    CommandName="landmarkname"></asp:LinkButton>
                                                <%--  <asp:ImageButton ID="imgServiceTypeview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="iservicetype" CausesValidation="False" CommandName="ServiceType"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblservicetype" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'
                                                    Visible="True" />
                                            </ItemTemplate>
                                        </asp:TemplateColumn>
                                        <asp:TemplateColumn>
                                            <HeaderStyle HorizontalAlign="left" Width="60px" CssClass="grid-header" VerticalAlign="Middle">
                                            </HeaderStyle>
                                            <ItemStyle HorizontalAlign="left" Width="60px" VerticalAlign="Top" CssClass="grid-first-item">
                                            </ItemStyle>
                                            <HeaderTemplate>
                                                <asp:LinkButton ID="lnklocktypeview" runat="server" Text='Lock Type' CommandArgument="ilocktype"
                                                    CommandName="locktype"></asp:LinkButton>
                                                <%-- <asp:ImageButton ID="imglocktypeview" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                        Visible="false" CommandArgument="ilocktype" CausesValidation="False" CommandName="locktype"
                                        OnClick="sortme"></asp:ImageButton>--%>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lbllocktypeview1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.locktypecode")%>'
                                                    Visible="True" />
                                                <asp:HiddenField ID="hndDailyRunId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.dailyrunid")%>' />
                                                <asp:HiddenField ID="hndDailyRunAtmId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>' />
                                                <asp:HiddenField ID="hndAtmOffId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.atmofficer1id")%>' />
                                                 <asp:HiddenField ID="hndAtmOffId2" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.atmofficer2id")%>' />
                                                <asp:HiddenField ID="hndAtmidView" Value='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'
                                                    runat="server" />
                                               <asp:HiddenField ID="Hdnisexistsinroute" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.isexistsinroute") %>' />
                                              <asp:HiddenField ID="Hdnindentid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.indentid") %>' />
                                              <asp:HiddenField ID="HdnMachinetype" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.stoptypeid") %>' />
                                              
                                            </ItemTemplate>
                                        </asp:TemplateColumn>


                                         <asp:TemplateColumn Visible="true"   >

                                         <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                                         </HeaderStyle>
                                         <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                                         </ItemStyle>
                                           <HeaderTemplate>
                                             <asp:LinkButton ID="lnkRunno" runat="server" Text='Run No' ></asp:LinkButton>
                                             
                                            </HeaderTemplate>

                                              <ItemTemplate>

                                                <asp:Label ID="lblRunno"  Visible="true"   CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.runno")%>'
                                                    />

                                              </ItemTemplate>
                                        
                                        </asp:TemplateColumn>


                                    </Columns>
                                </asp:DataGrid></div>
                        </td>
                    </tr>
                    <td width="100%" colspan="2">
                        <table cellspacing="1" cellpadding="1" width="100%">
                            <tr>
                                <td valign="top" align="left" width="10%">
                                    <asp:Button ID="btnUpdateAll" runat="server" AccessKey="S"    Text="Edit Record" Visible="false" >
                                    </asp:Button>&nbsp;&nbsp;
                                </td>
                            </tr>
				 <tr>
                            <td valign="top" align="Center" width="1%">
                                    <asp:Button ID="btnCancel" runat="server" AccessKey="C" Text="Exit" 
                                     Width="65px"></asp:Button>&nbsp;&nbsp;</td>
                            </tr>
                           


                        </table>
                    </td>
                    <%-- <tr>
        <td align="left" colspan="2">
            <img alt="" src="../../Images/combo.GIF">
            <span class="normalTextSmallerBold">Atm Id not Match with Atm Officer 1 Combo Access
            </span>
        </td>
    </tr>--%>
                </table>
                </table>
            </div>
    <%--   </ContentTemplate>
     </asp:UpdatePanel>--%>
    </form>
</body>
