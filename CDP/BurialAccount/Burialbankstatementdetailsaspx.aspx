<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="Burialbankstatementdetailsaspx.aspx.vb" Inherits="BASS.Burialbankstatementdetailsaspx" %>

<%--<%@ Reference Page="~/ErrMessage.aspx" %>
<%@ Reference Control="~/usercontrols/pagecount.ascx" %>
<%@ Register TagPrefix="SI" TagName="PagePosition" Src="../UserControls/pagecount.ascx" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <link href="../Css/Styles.css" type="text/css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <div style="height: 1000px" align="left">
        <table style="margin-top: 10px;">
            <tr>
                <td class="smlheading" width="25%">
                    Upload Excel File
                </td>
                <td>
                    <asp:FileUpload ID="FileUploadExcelFile" Width="250px" runat="server" />
                    <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass="btn" />
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Label ID="lblerrormessage" runat="server" CssClass="normaltextsmaller" Font-Size="Smaller"
                        ForeColor="Red" Font-Bold="true"></asp:Label>
                </td>
            </tr>
        </table>
        <asp:Label ID="lblMsg" runat="server" CssClass="normaltextsmaller" Font-Size="Smaller"
            Font-Bold="true"></asp:Label>
        <asp:GridView ID="gvBurialbankstatementdetails" runat="server" Width="100%" AutoGenerateColumns="false"
            OnRowDataBound="gvBurialbankstatementdetails_OnRowDataBound" HeaderStyle-BackColor="#eeeeee"
            EnableViewState="True" Font-Names="verdana" BorderColor="#ffffff">
            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
            <PagerStyle CssClass="smlheading"></PagerStyle>
            <AlternatingRowStyle CssClass="grid-alternate-item" />
            <Columns>
                <asp:TemplateField HeaderText="Errors" SortExpression="Errors">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblErrors" Width="300px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Errors")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="TYPE" SortExpression="TYPE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl2" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "TYPE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CUS CODE" SortExpression="CUS CODE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl3" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CUS CODE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="PRD CODE" SortExpression="PRD CODE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl4" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "PRD CODE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="LOCAT" SortExpression="LOCAT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "LOCAT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="LOCATION NAME" SortExpression="LOCATION NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="150px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "LOCATION NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Depost Branch" SortExpression="Depost Branch">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depost Branch")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Depost Branch Name" SortExpression="Depost Branch Name">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depost Branch Name")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DEP DATE" SortExpression="DEP DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DEP DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ADJ DATE" SortExpression="ADJ DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "ADJ DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CLG DATE" SortExpression="CLG DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CLG DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CR DATE" SortExpression="CR DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CR DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REC DATE" SortExpression="REC DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REC DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RTN DATE" SortExpression="RTN DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RTN DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REV DATE" SortExpression="REV DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REV DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REAL DATE" SortExpression="REAL DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REAL DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SLIP NO" SortExpression="SLIP NO">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SLIP NO")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DIV CD" SortExpression="DIV CD">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DIV CD")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DIVISION NAME" SortExpression="DIVISION NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DIVISION NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="HIR CD" SortExpression="HIR CD">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "HIR CD")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="HIERARCHY NAME" SortExpression="HIERARCHY NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "HIERARCHY NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ADJ" SortExpression="ADJ">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "ADJ")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="NOF INS" SortExpression="NOF INS">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "NOF INS")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SLIP AMOUNT" SortExpression="SLIP AMOUNT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SLIP AMOUNT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RECOVERED AMOUNT1" SortExpression="RECOVERED AMOUNT1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RECOVERED AMOUNT1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CUS" SortExpression="SUB CUS">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB CUS")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CUST NAME1" SortExpression="SUB CUSTOMER NAME1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB CUSTOMER NAME1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFOCODE1" SortExpression="DS ADDTNL INFO CODE1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDTNL INFO CODE1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION1" SortExpression="DS ADDITIONAL INFORMATION1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDITIONAL INFORMATION 1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE2" SortExpression="DS ADDTNL INFO CODE2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDTNL INFO CODE2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION2" SortExpression="DS ADDITIONAL INFORMATION2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDITIONAL INFORMATION 2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE3" SortExpression="DS ADDTNL INFO CODE3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDTNL INFO CODE3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION3" SortExpression="DS ADDITIONAL INFORMATION3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDITIONAL INFORMATION 3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE4" SortExpression="DS ADDTNL INFO CODE4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDTNL INFO CODE4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION4" SortExpression="DS ADDITIONAL INFORMATION4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDITIONAL INFORMATION 4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE5" SortExpression="DS ADDTNL INFO CODE5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDTNL INFO CODE5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION5" SortExpression="DS ADDITIONAL INFORMATION5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DS ADDITIONAL INFORMATION 5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="IN SL" SortExpression="IN SL">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "IN SL")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INST NO" SortExpression="INST NO">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INST NO")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INST DATE" SortExpression="INST DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INST DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INSTRUMENT AMOUNT" SortExpression="INSTRUMENT AMOUNT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INSTRUMENT AMOUNT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Instrument Type" SortExpression="Instrument Type">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Instrument Type")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ADJUSTED AMOUNT" SortExpression="ADJUSTED AMOUNT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "ADJUSTED AMOUNT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RECOVERED AMOUNT2" SortExpression="RECOVERED AMOUNT2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RECOVERED AMOUNT2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRN ON" SortExpression="DRN ON">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRN ON")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRAWN ON LOCATION" SortExpression="DRAWN ON LOCATION">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRAWN ON LOCATION")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRN BK" SortExpression="DRN BK">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRN BK")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRN BR" SortExpression="DRN BR">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRN BR")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CU" SortExpression="SUB CU">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB CU")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CUSTOMER NAME2" SortExpression="SUB CUSTOMER NAME2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB CUSTOMER NAME2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DR COD" SortExpression="DR COD">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DR COD")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRAWER NAME" SortExpression="DRAWER NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRAWER NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RTN" SortExpression="RTN">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RTN")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RETURN REASON" SortExpression="RETURN REASON">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RETURN REASON")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE1" SortExpression="INS ADDTNL INFO CODE1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="100px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDTNL INFO CODE1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL NFORMATION1" SortExpression="INS ADDITIONAL NFORMATION1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDITIONAL NFORMATION 1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE2" SortExpression="INS ADDTNL INFO CODE2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDTNL INFO CODE2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION2" SortExpression="INS ADDITIONAL INFORMATION2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" Width="120px" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDITIONAL INFORMATION 2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE3" SortExpression="INS ADDTNL INFO CODE3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDTNL INFO CODE3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION3" SortExpression="INS ADDITIONAL NFORMATION3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDITIONAL NFORMATION 3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE4" SortExpression="INS ADDTNL INFO CODE4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDTNL INFO CODE4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION4" SortExpression="INS ADDITIONAL INFORMATION4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDITIONAL INFORMATION 4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE5" SortExpression="INS ADDTNL INF OCODE5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDTNL INFO CODE5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION5" SortExpression="INS ADDITIONAL INFORMATION5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS ADDITIONAL INFORMATION 5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REMARKS 1" SortExpression="REMARKS1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REMARKS 1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REMARKS 2" SortExpression="REMARKS2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REMARKS 2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REMARKS 3" SortExpression="REMARKS3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REMARKS 3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="PICKUP POINT CODE" SortExpression="PICK UP POINT CODE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label Width="120px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "PICKUP POINT CODE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <%-- <asp:TemplateField HeaderText="Uploaded By" SortExpression="Uploadedby">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Uploadedby")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Uploaded On" Visible ="false"  SortExpression="UploadedOn">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label   CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "UploadedOn")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>--%>
            </Columns>
        </asp:GridView>
        <table style="margin-top: 10px;">
            <tr>
                <td align="center">
                 <asp:Button ID="btnOverWrite" runat="server" Text="Overwrite Existing & Submit" Visible="False" />&nbsp;&nbsp;
                    <asp:Button ID="BtnSubmit" runat="server" Text="Submit All" Visible="False"  />&nbsp;&nbsp;
                     <asp:Button ID="btnclear" runat="server" Text="Clear" Visible="False"  />&nbsp;&nbsp;
                   
                    
                    <%-- <asp:Button ID="btnView" runat="server" Text="View Claims" Height="27px" Width="90px"
                                Enabled="false" />--%>
                </td>
            </tr>
        </table>
    </div>
    <asp:HiddenField ID="hdnIsInsert" runat="server" Value="0" />
</asp:Content>
