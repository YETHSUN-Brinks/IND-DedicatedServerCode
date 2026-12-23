<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>

<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.branchemployees" MasterPageFile="~/MPBASSMain.master"
    EnableEventValidation="false" CodeFile="branchemployees.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0" />
    <font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
        alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0">&nbsp;Employee Master<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0" />
            &nbsp;Employee Details</font>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <script language="javascript" type="text/javascript">
        function getconfirmTerminate() {
            if (confirm("Do you want to Terminate this employee ?") == true)
                return true;
            else
                return false;
        }

        function ShowPopup() {
            var div = document.getElementById("div_popup");
            div.style.display = 'block';
        }

        function HidePopup() {
            var div = document.getElementById("div_popup");
            div.style.display = 'none';
        }
        function OpenWindow123(ID) {
            var width = 400;
            var height = 300;
            var left = parseInt((screen.availWidth / 2) - (width / 2));
            var top = parseInt((screen.availHeight / 2) - (height / 2));
            window.open("../branch/bemp/EmployeeDeleteReason.aspx?ID=" + ID, '', 'top=' + top + ',left=' + left + ',toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=500,height=150;');
            return false;
        }

        function openWindow(ID) {
            var colno, pid;
            var w = 500;
            var h = 150;
            var t = 300;
            var l = 300;
            var scrollbars = 1;
            var modal = 'yes';

            var reportWindow = "";
            reportWindow = window.open("EmployeeDeleteReason.aspx?ID='" + ID + "'" + '', '', "width=" + w + ",height=" + h + ",left=" + l + ",top=" + t + ',scrollbars=' + scrollbars + 'modal' + modal);
            reportWindow.focus();
            return false;
        }
    </script>
    <script type="text/javascript">
        function Close() {
            window.close();
            return true;
        }
    </script>
     <script  type="text/javascript">
      function openChildWindow() 
      {
         
      }
   </script>
   
   
    <style type="text/css">
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
        
        #div_Popup
        {
            display: none;
            position: fixed;
            top: 10%;
            left: 45%;
            height: 200px;
            width: 500px;
            background-color: White;
            border: 2px solid black;
        }
    </style>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="5%">
                            Employee Roll
                        </td>
                        <td class="smlheading" valign="top" width="5%">
                            Code
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Employee Name
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Agency
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Branch
                        </td>
                        <%-- <td class="smlheading" valign="top" width="18%">
                            Designation
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Sub Designation
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Status
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>--%>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="Ddlroletype" runat="server" CssClass="fr2">
                                <%-- <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                <asp:ListItem Text="Off Role" Value="Off Role"></asp:ListItem>
                                <asp:ListItem Text="On Role" Value="On Role"></asp:ListItem>--%>
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtempcode" runat="server" Width="150px" CssClass="fr2" MaxLength="10"> </asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:TextBox ID="txtfname" runat="server" CssClass="fr2" MaxLength="50"> </asp:TextBox>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlAgency" runat="server" Width="150px" CssClass="fr2" DataTextField="agencyname"
                                DataValueField="agencyid" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <%-- <td valign="top">
                            <asp:DropDownList ID="ddldesg" runat="server" CssClass="fr2" AutoPostBack="true"
                                DataTextField="employeetype" DataValueField="employeetypeid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlsubdesg" runat="server" CssClass="fr2" DataTextField="employeetype"
                                DataValueField="employeetypeid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top">
                            <asp:DropDownList ID="ddlstatus" runat="server" CssClass="fr2" DataTextField="statusname"
                                DataValueField="statusid">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                        <td>
                        <asp:Button ID="btnExporttoexcel" Visible ="true"  runat ="server" Text ="Export To Excel" />
                        </td>--%>
                    </tr>
                    <tr>
                        <td class="smlheading" valign="top" width="18%">
                            Designation
                        </td>
                        
                        <td class="smlheading" valign="top" width="18%">
                            Status
                        </td>
                        <td class="smlheading" valign="top" width="18%" style="visibility:hidden">
                            Sub Designation
                        </td>
                        <td>
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:DropDownList ID="ddldesg" runat="server" CssClass="fr2" AutoPostBack="true"
                                DataTextField="employeetype" DataValueField="employeetypeid">
                            </asp:DropDownList>
                        </td>
                        
                        <td valign="top">
                            <asp:DropDownList ID="ddlstatus" runat="server" CssClass="fr2" DataTextField="statusname"
                                DataValueField="statusid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" style="visibility:hidden">
                            <asp:DropDownList ID="ddlsubdesg" runat="server" CssClass="fr2" DataTextField="employeetype"
                                DataValueField="employeetypeid">
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../../images/search1.gif"
                                AlternateText="Search" AccessKey="s"></asp:ImageButton>
                        </td>
                        <td>
                            <asp:Button ID="btnExporttoexcel" Visible="false"  runat="server" Text="Export To Excel" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <%--  <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">--%>
            </td>
        </tr>
        <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgbranchemployees" DataKeyField="employeeid" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="15%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" runat="server" Visible='<%#Session("IsAddAllowed")%>' NavigateUrl='editbranchemployees.aspx?flg=1'
                                    ImageUrl="../../../images/new.gif" AccessKey="a"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="hdnlbllocid" runat="server" Visible="False" Text='<%#DataBinder.Eval(Container, "DataItem.employeeid")%>'></asp:Label>
                                <asp:HyperLink ID="hledit" runat="server" Visible='<%#ChkIsApprovedTerminate(Session("IsEditAllowed"),DataBinder.Eval(Container, "DataItem.isapprovedterminate"),DataBinder.Eval(Container, "DataItem.isterminate"),DataBinder.Eval(Container, "DataItem.isterminatereject"))%>'
                                    ImageUrl="../../../images/icon-pencil.gif" AccessKey="e"></asp:HyperLink>
                                <asp:HyperLink ID="hlapprove" runat="server" EnableViewState="True" ImageUrl="../../../images/approve.GIF"
                                    Visible='<%# CheckApprive(DataBinder.Eval(Container, "DataItem.isapproved"))%>'></asp:HyperLink>
									
									
									 <%-- Transfer Employee --%>
                                <asp:HyperLink ID="hltransferemp" ToolTip="Transfer Employee" runat="server" Visible='<%#ChkIsApprovedTerminate(Session("IsEditAllowed"),DataBinder.Eval(Container, "DataItem.isapprovedterminate"),DataBinder.Eval(Container, "DataItem.isterminate"),DataBinder.Eval(Container, "DataItem.isterminatereject"))%>'
                                    ImageUrl="../../../images/action_forward.gif"></asp:HyperLink>


                                <%--END --%>
									
									
                               <%-- <asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed") %>' AlternateText="Delete" 
                                    CommandName="delete" CausesValidation="False" ID="cmddel"></asp:ImageButton>--%>
                                   
                                    <%--<asp:ImageButton runat="server" EnableViewState="False" ImageUrl="../../../images/icon-delete.gif"
                                    Visible='<%#Session("IsDeleteAllowed") %>' AlternateText="Delete" OnClientClick="window.open('EmployeeDeleteReason.aspx?ID=<%#DataBinder.Eval(Container, DataItem.employeeid)%>','','width=500, height=200,top=200,left=300,resizable=1,scrollbars=1')"
                                    CommandName="delete" CausesValidation="False" ID="ImageButton1"></asp:ImageButton>--%>                                  
                                    
                                   <% If Session("IsDeleteAllowed") = 0 Then%>
                                 <button type="button"  enableviewstate="False" style="border: none; "
                                    causesvalidation="False" id="cmddel" onclick="window.open('EmployeeDeleteReason.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.employeeid")%>','','width=500, height=200,top=200,left=300,resizable=1,scrollbars=1')">
                                    <img alt="Delete" src="../../../images/icon-delete.gif" visible='<%#Session("IsDeleteAllowed") %>' style="cursor: pointer; cursor: hand;
                                        margin-left: 5px;" /></button>

                                    <% End If%>
                                        <%--<button type="button" enableviewstate="False" value="Del" name ="Del" title ="Del" 
                                    causesvalidation="False" id="cmddel" onclick="window.open('EmployeeDeleteReason.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.employeeid")%>','','width=500, height=200,top=200,left=300,resizable=1,scrollbars=1')">
                                   </button>--%>

                                <asp:HyperLink runat="server" EnableViewState="true" ImageUrl="../../../Images/GoldKey.gif"
                                    ToolTip="Edit Terminate Employee" ID="hleditterminate" Visible='<%# ChkIsTerminateApprove(session("IsEditAllowed"),DataBinder.Eval(Container, "DataItem.statusid"),DataBinder.Eval(Container, "DataItem.isterminate"),DataBinder.Eval(Container, "DataItem.isterminatereject"),DataBinder.Eval(Container, "DataItem.isapproved"),DataBinder.Eval(Container, "DataItem.isapprovedterminate")) %>'></asp:HyperLink>
                                <asp:HyperLink runat="server" EnableViewState="False" ImageUrl="../../../Images/close.gif"
                                    ToolTip="Resigned Employee" ID="hlterminate" Visible='<%# ChkIsTerminate(session("IsDeleteAllowed"),DataBinder.Eval(Container, "DataItem.statusid"),DataBinder.Eval(Container, "DataItem.isterminate"),DataBinder.Eval(Container, "DataItem.isterminatereject"),DataBinder.Eval(Container, "DataItem.isapproved"),DataBinder.Eval(Container, "DataItem.isapprovedterminate")) %>'></asp:HyperLink>
                                <asp:HyperLink runat="server" EnableViewState="true" ImageUrl="../../../Images/approve2.gif"
                                    ToolTip="Approve Terminate Employee" ID="hlapproveterminate" Visible='<%# ChkIsTerminateApprove(session("IsApproveAllowed"),DataBinder.Eval(Container, "DataItem.statusid"),DataBinder.Eval(Container, "DataItem.isterminate"),DataBinder.Eval(Container, "DataItem.isterminatereject"),DataBinder.Eval(Container, "DataItem.isapproved"),DataBinder.Eval(Container, "DataItem.isapprovedterminate")) %>'></asp:HyperLink>
                            <%--<button enableviewstate="false" style="border: none; "
                                    causesvalidation="False" id="Button1" onclick="window.open('EmployeeEnableReason.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.employeeid")%>','','width=500, height=200,top=200,left=300,resizable=1,scrollbars=1')">
                                    <img runat="server" alt="Enable" src="../../../images/checkmark.gif" visible='<%#Session("IsDeleteAllowed") %>' style="cursor: pointer; cursor: hand;
                                        " /></button>--%>
                                      <%-- margin-left: 5px; width:8px; height:12px;--%>
                             <%-- <asp:ImageButton ID="Button1" ToolTip="Enable" CommandName="Enable" CommandArgument='<%#Eval("employeeid")%>' runat="server" AlternateText="Enable"
                                    ImageUrl="~/Images/checkmark.gif" Visible='<%#ChkViewEnable(Session("IsEditAllowed"),DataBinder.Eval(Container, "DataItem.statusid"))%>' />--%>
                         <%-- <button text="T" style="border: none; " causesvalidation="False" id="Button11" onclick="window.open('EmployeeEnableReason.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.employeeid")%>','','width=500, height=200,top=200,left=300,resizable=1,scrollbars=1')">
                                    <img id="Img1" runat="server" alt="Enable" src="../../../images/checkmark.gif" visible='<%#Session("IsDeleteAllowed") %>' style="cursor: pointer; cursor: hand; " />
                          </button>--%>
                                        
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="10.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbemployeecode" runat="server" Text='Code' CommandArgument="ibemployeecode"
                                    CommandName="employeecode" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibemployeecode" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibemployeecode" CommandName="employeecode" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblemployeecode" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "employeecode")%>'
                                    runat="server" />
                                <asp:Label ID="hdnemployeecode" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.employeecode") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="17.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="17.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbfname" runat="server" Text='Employee Name' CommandArgument="ibfname"
                                    CommandName="firstname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibfname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibfname" CommandName="firstname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblfname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "firstname")%>'
                                    runat="server" />
                                <asp:Label ID="hdnfname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.firstname") %>'
                                    Visible="False" />
                                <asp:Label ID="Lbllname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "lname")%>'
                                    runat="server" />
                                <asp:Label ID="hdnlname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.lname") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="13.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="13.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbdesignation" runat="server" Text='Designation' CommandArgument="ibdesignation"
                                    CommandName="designation" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibdesignation" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibdesignation" CommandName="designation" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lbllname1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "designation")%>'
                                    runat="server" />
                                <asp:Label ID="hdnlname1" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.designation") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="12.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="12.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbemployeetype" runat="server" Text='Sub Designation' CommandArgument="ibemployeetype"
                                    CommandName="employeetype" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibemployeetype" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibemployeetype" CommandName="employeetype" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "employeetype")%>'
                                    runat="server" />
                                <asp:Label ID="Label2" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.employeetype") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="12.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="12.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbRole" runat="server" Text='Role' CommandArgument="ibRole"
                                    CommandName="role" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibrole" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibrole" CommandName="role" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblRole" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Role")%>'
                                    runat="server" />                                
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="12.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="12.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="Lbbranchname" runat="server" Text='Branch Name' CommandArgument="ibbranchname"
                                    CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="Ibbranchname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibbranchname" CommandName="branchname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                                <asp:Label ID="hdnbranchname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstatusname" runat="server" Text='Status' CommandArgument="ibstatusname"
                                    CommandName="statusname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstatusname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibstatusname" CommandName="statusname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstatusname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statusname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="12%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbEmpRole" runat="server" Text='Emp Roll' CommandArgument="ibEmpRole"
                                    CommandName="EmpRole" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibEmpRole" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibEmpRole" CommandName="EmpRole" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblEmpRole" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "EmployeeRollType")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                      <%--  <asp:BoundColumn HeaderText ="Agency Name" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller"  DataField ="agencyname"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText ="Atm Officer" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller" DataField ="AtmOfficer"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText ="Gun Man" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller" DataField ="GunMan"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText ="Loader" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller" DataField ="Loader"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText ="Driver" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller" DataField ="Driver"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText ="House Keeper" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller" DataField ="HouseKeeper"></asp:BoundColumn>
                        <asp:BoundColumn HeaderText ="NA" Visible ="false"  ItemStyle-CssClass ="normalTextSmaller" DataField ="NA"></asp:BoundColumn>--%>
                        <%-- <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="12%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lnkRoleType" runat="server" Text='Role Type' CommandArgument="ibstatusname"
                                        CommandName="RoleType" OnClick="SortMe">
                                    </asp:LinkButton>
                                       <asp:ImageButton ID="ibstatusname" runat="server" AlternateText="Sort" ImageUrl="../../../images/up.gif"
                                    Visible="false" CommandArgument="ibstatusname" CommandName="RoleType" CausesValidation="False"
                                    OnClick="SortMe">
                                </asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblRoleType" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "EmployeeRollType")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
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
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                    HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <%--<div id="div_Popup">
        <table>
            <tr>
                <td style="width: 20%">
                    <asp:Label ID="lblReason" runat="server" Text="Reason"></asp:Label>
                    <span style="color: red; font-size: larger">*</span>
                </td>
                <td style="width: 80%">
                    <asp:TextBox ID="txtReason" TextMode="MultiLine" runat="server" Width="300px" Height="60px"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Button ID="btnDelete" runat="server" Width="120px" Text="Submit" />
                    <asp:Button ID="btnCancel" runat="server" Width="120px"
                        Text="Cancel" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td>
                    <asp:Label ID="lblMsg" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
        <asp:HiddenField ID ="hdnEmpid" runat ="server" Value ="0" />
    </div>--%>
</asp:Content>
