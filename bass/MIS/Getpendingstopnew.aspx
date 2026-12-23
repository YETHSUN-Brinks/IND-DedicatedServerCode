<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Getpendingstopnew.aspx.vb"
    Inherits="BASS.Getpendingstopnew" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        body
        {
            margin: 0;
            padding: 0;
            height: 100%;
        }
        
        .modal
        {
            display: none;
            position: absolute;
            top: 0px;
            left: 0px;
            background-color: black;
            z-index: 100;
            opacity: 0.8;
            filter: alpha(opacity=60);
            -moz-opacity: 0.8;
            min-height: 100%;
        }
        
        #divImage
        {
            display: none;
            z-index: 1000;
            position: fixed;
            top: 0;
            left: 0;
            background-color: White;
            height: 550px;
            width: 600px;
            padding: 3px;
            border: solid 1px black;
        }
    </style>
    <link href="<%=Application("APPLICATION_PATH")%>/css/styles.css" type="text/css"
        rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">
    <ajaxToolkit:ToolkitScriptManager ID="toolkitScriptManager1" runat="server">
    </ajaxToolkit:ToolkitScriptManager>
    <div>
        <table width="100%">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <asp:Label runat="server" ID="lblheader"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="middle">
                                <font face="arial" size="2">
                                    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
                                        href="../default.aspx" title="Home">Home</a></font>&nbsp;
                                    <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;View ATM Pending photos / videos
                                    &nbsp;</font>
                            </td>
                            <td align="right">
                                <font face="arial" color="#000000" size="2">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="354" colspan="2">
                    <img height="5" alt="" hspace="0" src="images/0x0.gif" width="1" border="0">
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td class="smlheading" valign="top" width="10%">
                    Date
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Branch
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Billing Customer
                </td>
                <td class="smlheading" valign="top" width="10%">
                    Service Customer
                </td>
                <td class="smlheading" valign="top" width="10%">
                    <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="10%">
                    <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" MaxLength="10" Width="90%">	</asp:TextBox>
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                        ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None"> </asp:RegularExpressionValidator>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" Width="90%" DataTextField="branchname"
                        DataValueField="branchid" AutoPostBack="true">
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:DropDownList ID="ddlbilltocust" runat="server" CssClass="fr2" Width="90%" DataTextField="billtocustomer"
                        DataValueField="billtocustomerid">
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width="90%" DataTextField="customername"
                        DataValueField="customerid">
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                        AccessKey="s"></asp:ImageButton>
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td class="smlheading" valign="top" width="10%">
                    Route No
                </td>
                <td class="smlheading" valign="top" width="10%">
                    ATM Number
                    <%-- Status--%>
                </td>
                <td class="smlheading" valign="top" width="10%">
                  Type
                </td>
                <td class="smlheading" valign="top" width="10%">
                 <%-- Route Type--%>
                </td>
                <td class="smlheading" valign="top" width="10%">
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="10%">
                    <asp:DropDownList ID="ddlrouteid" runat="server" CssClass="fr2" Width="90%" DataTextField="RouteNo"
                        DataValueField="Routeid">
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:TextBox ID="txtstop" runat="server" Width="90%"></asp:TextBox>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:DropDownList ID="ddltype" runat="server" CssClass="fr2" Width="90%" >
                        <asp:ListItem Value="0">Both</asp:ListItem>
                        <asp:ListItem Value="1">Photos</asp:ListItem>
                        <asp:ListItem Value="2">Videos</asp:ListItem>  
                                            
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:DropDownList ID="ddlroutetype" runat="server" CssClass="fr2" Width="90%" Visible="false"  >
                        <asp:ListItem Value="0">All</asp:ListItem>
                        <asp:ListItem Value="1">PDA</asp:ListItem>
                        <asp:ListItem Value="2">NO PDA</asp:ListItem>                       
                    </asp:DropDownList>
                </td>
                <td valign="top" align="left" width="10%">
                    <asp:Button ID="Button1" runat="server" Text="Export To Excel" Visible="false"  />
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr class="smlheading" valign="top" width="10%" colspan="4">
                <td>
                    <hr />
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr class="smlheading" valign="top" width="10%" colspan="4" bgcolor="#D3D3D3" runat="server"
                id="headerid">
                <td>
                <%--    <asp:Label ID="Label2" runat="server" Text="Pending Photo & Video." Font-Bold="true"></asp:Label>--%>
                    <%--<asp:Label ID="Label1" runat="server" Text="Total Records :" Font-Bold="true"></asp:Label>--%>
                    &nbsp;&nbsp;&nbsp;
                    <%--  <asp:Label ID="lbltotalcount" runat="server" Text="Total Records:" Font-Bold="true"></asp:Label>--%>
                    <%--  &nbsp;&nbsp;&nbsp;--%>
                    <asp:Label ID="Label3" runat="server" Text="Total Pending Photos:" Font-Bold="true"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lbltotalrecords" runat="server" Visible="false"></asp:Label>
                         &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                     <asp:Label ID="Label1" runat="server" Text="Total Pending Videos:" Font-Bold="true"></asp:Label>
                    &nbsp;
                    <asp:Label ID="lbltotalrecordsvideo" runat="server" Visible="false"></asp:Label>

                </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                    <asp:DataGrid ID="dggetcdp" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                        BorderColor="#ffffff" AllowPaging="True" PageSize="50">
                        <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                        <Columns>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbranch" runat="server" Text='Branch' CommandArgument="ibbranch"
                                        CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbranch" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CommandArgument="ibbranch" CommandName="branchname" CausesValidation="False"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="05%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="03%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lrouteno" runat="server" Text='Route #' CommandArgument="ibrouteno"
                                        CommandName="runno" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibrouteno" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibrouteno" CommandName="runno"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrouteno" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "runno")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbilltocust" runat="server" Text='BillTocustomer' CommandArgument="ibbilltocust"
                                        CommandName="billtocustomer" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibbilltocust" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibbilltocust" CommandName="billtocustomer"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblbilltocust" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lcustname" runat="server" Text='Customer Name' CommandArgument="ibcustname"
                                        CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcustname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibcustname" CommandName="customername"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lstopname" runat="server" Text='Atm Number' CommandArgument="ibstopname"
                                        CommandName="atmnumber" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibstopname" CommandName="atmnumber"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                         <%--   <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lstopdesc" runat="server" Text='Stop Descp' CommandArgument="ibstopdesc"
                                        CommandName="stopdesc" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibstopdesc" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibstopdesc" CommandName="stopdesc"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblstopdesc" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.custatmnumber")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                            <%--   <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lrundate" runat="server" Text='Date' CommandArgument="ibrundate"
                                        CommandName="rundate" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibrundate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibrundate" CommandName="rundate"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblrundate" CssClass="normalTextSmaller" Text='<%# Eval("rundate", "{0:dd/MM/yyyy}")%>'
                                        runat="server" />
                                    
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                        <%--    <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lremarks" runat="server" Text='Status' CommandArgument="ibremarks"
                                        CommandName="Remarks" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibremarks" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibremarks" CommandName="Remarks"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblremarks" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Remarks")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lAtmO1Name" runat="server" Text='Atm Officer1' CommandArgument="ibAtmO1Name"
                                        CommandName="AtmO 1 Name" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibAtmO1Name" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibAtmO1Name" CommandName="AtmO 1 Name"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblAtmO1Name" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "AtmO 1 Name")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="10%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lAtmO2Name" runat="server" Text='Atm Officer2' CommandArgument="ibAtmO2Name"
                                        CommandName="AtmO 2 Name" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibAtmO2Name" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibAtmO2Name" CommandName="AtmO 2 Name"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblAtmO2Name" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "AtmO 2 Name")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lcustmobno1" runat="server" Text='Cust 1 cell' CommandArgument="ibcustmobno1"
                                        CommandName="AtmO 1 Cell Number" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcustmobno1" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibcustmobno1" CommandName="AtmO 1 Cell Number"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustmobno1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "AtmO 1 Cell Number")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lcustmobno2" runat="server" Text='Cus 2 cell' CommandArgument="ibcustmobno2"
                                        CommandName="AtmO 2 Cell Number" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibcustmobno2" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibcustmobno2" CommandName="AtmO 2 Cell Number"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustmobno2" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "AtmO 2 Cell Number")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>
                          <%--   <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lroutetype" runat="server" Text='Route Type' CommandArgument="ibroutetype"
                                        CommandName="routetype" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibroutetype" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibroutetype"
                                        CommandName="routetype"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblroutetype" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "routetype")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>

                            <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lphoto" runat="server" Text='Photo Pending' CommandArgument="ibphoto"
                                        CommandName="Photo_Synchronization_Pending" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibphoto" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibphoto" CommandName="Photo_Synchronization_Pending"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustmobno2" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Photo_Synchronization_Pending")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateColumn>

                              <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="08%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="08%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lVideo" runat="server" Text='Video Pending' CommandArgument="ibVideo"
                                        CommandName="Video_Synchronization_Pending" OnClick="SortMe"></asp:LinkButton>
                                    <asp:ImageButton ID="ibVideo" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                        Visible="false" CausesValidation="False" CommandArgument="ibVideo" CommandName="Video_Synchronization_Pending"
                                        OnClick="SortMe"></asp:ImageButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblcustmobno2" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Video_Synchronization_Pending")%>'
                                        runat="server" />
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
                    <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                        HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
