<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true"
    CodeFile="CheckList.aspx.vb" Inherits="BASS.CheckList" %>
    
    <%--<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControl/Pageing.ascx" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <%--<table>
        <tr>
            <td>
            <font face="arial" size="1">Employee Check Status</font>
                
            </td>
        </tr>
    </table>--%>
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;e-Routing</font><img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;Timesheet</font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
<table class="tan-border" cellspacing="0" cellpadding="0" width="100%" border="0">
<tr>
<td>

    <table  cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td width="25%">
                &nbsp;
            </td>
            <td valign="top" align="left" width="8%">
                <%--<input id="Submit1" accesskey="s" type="submit" value="Log In  Multiple" name="lbsubmit"
                  onclick ="callmethod()"    runat="server" >--%>
                <asp:Button ID="BtnLogin" Text="Check In Users" runat="server" />
            </td>
            <td valign="top" align="left" width="8%">
                <%--<input id="Submit1" accesskey="s" type="submit" value="Logout Users" name="lbsubmit"
                    runat="server">--%>
                    <asp:Button ID="BtnLogout" Text="Check Out Users"  runat="server" />
            </td>
            <td valign="top" align="left"  visible="false" width="10%">
                <%--<input id="Submit2" accesskey="e" type="submit" value="Cancel " name="lbSave" runat="server">--%>
                <asp:Button ID="BtnCancel"  Visible="false" Text="Cancel " runat="server" />
                <asp:Button ID="BtnHome" Text="Home "  runat="server"  />
            </td>
            <td valign="top" align="left" width="15%">
                <%--<input id="Btn" runat="server" accesskey="c" type="button" value="Home">--%>
                 
                 <%--<asp:LinkButton ID ="as" PostBackUrl="~/default.aspx"></asp:LinkButton>--%>
            </td>
            <td width="34%">
            </td>
        </tr>
    </table>
    <%-- <tr>
        <td valign="top" bgcolor="#ffffff" colspan="2" height="1">
            <img height="1" src="../../images/0x0.gif" border="0">
        </td>
    </tr>
    <tr>
        <td valign="top" bgcolor="#000000" colspan="2" height="1">
            <img height="1" src="../../images/0x0.gif" border="0">
        </td>
    </tr>--%>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="smlheading" valign="top" width="20%">
                Employee Name
            </td>
            <%--<td class="smlheading" valign="top" width="8%">
                Middel Name
            </td>
            <td class="smlheading" valign="top" width="8%">
                Last Name
            </td>--%>
            <td class="smlheading" valign="top" width="20%">
                Branch
            </td>
            <td class="smlheading" valign="top" width="20%">
                Designation
            </td>
            <td class="smlheading" valign="top" width="20%">
                Status
            </td>
            <td width="20%">
                <asp:Label ID="lblsearch" Visible="False" runat="server"></asp:Label>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" width="20%">
                <asp:TextBox ID="Textfname" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
            <%--<td valign="top" width="8%">
                <asp:TextBox ID="Textmname" runat="server" CssClass="fr2"></asp:TextBox>
            </td>
            <td valign="top" width="8%">
                <asp:TextBox ID="Textlname" runat="server" CssClass="fr2"></asp:TextBox>
            </td>--%>
            <td valign="top" width="20%">
                <asp:DropDownList DataValueField ="branchid" DataTextField ="branchname" runat="server" ID="drbranch">
                </asp:DropDownList>
            </td>
            <td valign="top" width="20%">
                <asp:DropDownList DataValueField ="employeetypeid" DataTextField ="employeetype" runat="server" ID="drrole">
                </asp:DropDownList>
                  <%--<asp:DropDownList ID="drrole" runat="server">
                    <asp:ListItem Value="TestData1">--Select--</asp:ListItem>
                    <asp:ListItem Value="ATM">ATM</asp:ListItem>
                    <asp:ListItem Value="Driver">Driver</asp:ListItem>
                    <asp:ListItem Value="Gunman">Gunman</asp:ListItem>
                    <asp:ListItem Value="loader">loader</asp:ListItem>
                 </asp:DropDownList>--%>
            </td>
              <td class="smlheading" valign="top" width="20%">
                <asp:DropDownList   runat="server" ID="DdStatus">   </asp:DropDownList>
            </td>
            <td width="20%">
                <asp:ImageButton ID="ibsearch" AccessKey="S" runat="server" AlternateText="Search"
                    ImageUrl="~/Images/search1.gif"></asp:ImageButton>
            </td>
        </tr>
    </table>
    
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td valign="top" bgcolor="#000000" colspan="2" height="1">
                <img height="1" src="../Images/0x0.GIF" border="0"></td>
        </tr>
        <tr>
        <td valign="top" bgcolor="#ffffff" colspan="2" height="400">
        <asp:DataList ID="dlbc"   runat="server" Width="100%" HeaderStyle-ForeColor="#ffffff"
            HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" BorderStyle="None"
            CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderColor="#ffffff">
            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
            <AlternatingItemStyle BackColor="#eeeeee" CssClass="grid-alternate-item"></AlternatingItemStyle>
            <HeaderTemplate>
                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                    <tr>
    
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="lnkfullname"  OnClick="SortMe" runat="server" Text='Employee Name' CommandArgument="ImgFullname"
                                CommandName="fullname"></asp:LinkButton>
                            <asp:ImageButton ID="ImgFullname"  runat="server" AlternateText="Sort" 
                                Visible="false"  CausesValidation="False" >
                            </asp:ImageButton>
                        </td>
                        <td width="8%" valign="top">
                            <asp:LinkButton ID="LnkStatus" OnClick="SortMe" runat="server" Text='Status' CommandArgument="ImgStatus"
                                CommandName="ischeck"></asp:LinkButton>
                            <asp:ImageButton ID="ImgStatus" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif" 
                                Visible="false" CommandArgument="ImgStatus"  CausesValidation="False" CommandName="ischeck">
                            </asp:ImageButton>
                        </td>
                        <td width="10%" valign="top">
                            <asp:LinkButton ID="Lnkemployeetype"  OnClick="SortMe" runat="server" Text='Designation' CommandArgument="Imgemployeetype"
                                CommandName="employeetype"></asp:LinkButton>
                            <asp:ImageButton ID="Imgemployeetype" runat="server" AlternateText="Sort"
                                Visible="false" CommandArgument="Imgemployeetype" CausesValidation="False" CommandName="employeetype">
                            </asp:ImageButton>
                        </td>
                        <td width="10%" valign="top">
                            <asp:LinkButton ID="LnkBranch" OnClick="SortMe" runat="server" Text='Branch' CommandArgument="ImgBranch"
                                CommandName="branchname"></asp:LinkButton>
                            <asp:ImageButton ID="ImgBranch" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                Visible="false" CommandArgument="ImgStatus"  CausesValidation="False" CommandName="branchname">
                            </asp:ImageButton>
                        </td>
                        
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LnkCheckInBy" OnClick="SortMe" runat="server" Text='Check In by' CommandArgument="ImgCheckInBy"
                                CommandName="checkinempname"></asp:LinkButton>
                            <asp:ImageButton ID="ImgCheckInBy" runat="server" AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                Visible="false" CommandArgument="ImgCheckInBy"  CausesValidation="False" CommandName="checkinempname">
                            </asp:ImageButton>
                        </td>
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LnkInDate" runat="server"  OnClick="SortMe" Text='Check In Time' CommandArgument="ImgInDate"
                                CommandName="Checkindatetime"></asp:LinkButton>
                            <asp:ImageButton ID="ImgInDate" runat="server" AlternateText="Sort"  ImageUrl="~/Images/up.gif"
                                Visible="false" CommandArgument="ImgInDate" CausesValidation="False" CommandName="Checkindatetime">
                            </asp:ImageButton>
                        </td>
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LnkCheckOutBy" runat="server" OnClick="SortMe" Text='Check Out by' CommandArgument="ImgCheckOutBy"
                                CommandName="checkoutempname"></asp:LinkButton>
                            <asp:ImageButton ID="ImgCheckOutBy" runat="server"   AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                Visible="false" CommandArgument="ibGAN" CausesValidation="False" CommandName="checkoutempname">
                            </asp:ImageButton>
                        </td>
                        
                        <td width="15%" valign="top">
                            <asp:LinkButton ID="LnkOutDate" runat="server"  OnClick="SortMe" Text='Check Out Time' CommandArgument="ImgOutDate"
                                CommandName="checkoutdatetime"></asp:LinkButton>
                            <asp:ImageButton ID="ImgOutDate" runat="server"  AlternateText="Sort" ImageUrl="~/Images/up.gif"
                                Visible="false" CommandArgument="ibGAN" CausesValidation="False" CommandName="checkoutdatetime">
                            </asp:ImageButton>
                        </td>
    
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table cellspacing="2" cellpadding="1" border="0" width="100%">
                    <tr>
       
                        <td valign="top" width="15%" align="left">    
                            <asp:Label ID="LblFullname"  CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.fullname")%>'></asp:Label>
                        </td>
                        <td valign="top" width="8%" align="left">    
                            <asp:Label ID="LblStatusId"  CssClass="normalTextSmaller"  Visible="false" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.ischeck")%>'></asp:Label>
                            <asp:Label ID="LblStatus"  CssClass="normalTextSmaller" runat="server" Text="" ></asp:Label>
                        </td>
                        <td valign="top" width="10%" align="left">
                            <asp:Label ID ="Label3" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.employeetype")%>'
                                CommandName='st'></asp:Label>
                                
                        </td>
                        <td valign="top" width="10%" align="left">
                            <asp:Label ID ="Label2" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.branchname")%>'
                                CommandName='st'></asp:Label>
                        </td>
                  <%--      <td valign="top" width="10%" align="left">    
                            <asp:Label ID="LblUserNameLogIn"  CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.branch")%>'></asp:Label>
                        </td>--%>
                        <td valign="top" width="15%" align="left">    
                            <asp:Label ID="Label1"  CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.checkinempname")%>'></asp:Label>
                        </td>
                        
                        <td valign="top" width="15%" align="left">
                            <asp:Label ID="LblUserDateTimeLogIn"  CssClass="normalTextSmaller" runat="server" Text='<%# getdate1(DataBinder.Eval(Container,"DataItem.Checkindatetime"))%>'></asp:Label>
                        </td>
                        <td valign="top" width="15%" align="left">                            
                            <asp:Label ID="LblUserNameLogOut"  CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.checkoutempname")%>'></asp:Label>
                        </td>                        
                        <td valign="top" width="15%" align="left">
                            <%--<asp:LinkButton ID="LinkButton8" CssClass="normalTextSmaller" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.logoutdatetime")%>'
                                CommandName='select'>
                            </asp:LinkButton>--%>
                            <asp:Label ID="LblUserDateTimeLogOut"  CssClass="normalTextSmaller" runat="server" Text='<%# getdate1(DataBinder.Eval(Container,"DataItem.Checkoutdatetime"))%>'></asp:Label>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </asp:DataList>
        </td>
        </tr>
    </table>
      <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td width="10%" colspan="5">
                &nbsp;
            </td>
            <td width="60%" align="left">
                <asp:Label ID="lblpagecount" runat="server" CssClass="normalTextSmaller"></asp:Label>
                <%--<BA:PagePosition ID="PagePosition" Visible="True" runat="server" />--%>
            </td>
            <td width="40%" align="right">
               <%-- <asp:HyperLink ID="lbprev" runat="server" CssClass="normalTextSmaller" Text='&lt'></asp:HyperLink>
                <asp:HyperLink ID="lbnext" runat="server" CssClass="normalTextSmaller" Text='&gt'></asp:HyperLink>--%>
                <asp:DropDownList ID="ddlpages" runat="server" AutoPostBack="True">    </asp:DropDownList>
                            
            </td>
        </tr>
    </table>
    </td>
</tr>
<tr>
<td>
<asp:Label ID="Label4" runat="server"  CssClass="normalTextSmaller"  ForeColor="red" Text="* "></asp:Label>
<asp:Label ID="LblFooter" runat="server"  CssClass="normalTextSmaller"  Font-Bold="true" Text="Search : ALT+S"></asp:Label>
</td>
</tr>
</table>
</asp:Content>
