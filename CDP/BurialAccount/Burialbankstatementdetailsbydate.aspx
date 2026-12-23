<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Burialbankstatementdetailsbydate.aspx.vb"
    Inherits="Burial_Burialbankstatementdetailsbydate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:GridView ID="gvBurialbankstatementdetailsbydate"  runat="server"
            AutoGenerateColumns="false" HeaderStyle-BackColor="#eeeeee" 
            EnableViewState="True" 
            
             Font-Names="verdana" BorderColor="#ffffff"
          >
            <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
            <PagerStyle CssClass="smlheading"></PagerStyle>
            <AlternatingRowStyle CssClass="grid-alternate-item" />
            <Columns>
                <asp:TemplateField HeaderText="BurialbankstatementdetailsId" Visible="false" SortExpression="BurialbankstatementdetailsId">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "BurialbankstatementdetailsId")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="TYPE" SortExpression="TYPE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "TYPE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CUS CODE" SortExpression="CUS_CODE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CUS_CODE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="PRD CODE" SortExpression="PRD_CODE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "PRD_CODE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="LOCAT" SortExpression="LOCAT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "LOCAT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="LOCATION NAME" SortExpression="LOCATION_NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="150px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "LOCATION_NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Depost Branch" SortExpression="Depost_Branch">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depost_Branch")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Depost Branch Name" SortExpression="Depost_Branch_Name">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depost_Branch_Name")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DEP DATE" SortExpression="DEP_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DEP_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ADJ DATE" SortExpression="ADJ_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "ADJ_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CLG DATE" SortExpression="CLG_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CLG_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="CR DATE" SortExpression="CR_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "CR_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REC DATE" SortExpression="REC_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REC_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RTN DATE" SortExpression="RTN_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RTN_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REV DATE" SortExpression="REV_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REV_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REAL DATE" SortExpression="REAL_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" Width ="80px" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REAL_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SLIP NO" SortExpression="SLIP_NO">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SLIP_NO")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DIV CD" SortExpression="DIV_CD">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DIV_CD")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DIVISION NAME" SortExpression="DIVISION_NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DIVISION_NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="HIR CD" SortExpression="HIR_CD">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "HIR_CD")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="HIERARCHY NAME" SortExpression="HIERARCHY_NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "HIERARCHY_NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ADJ" SortExpression="ADJ">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "ADJ")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="NOF INS" SortExpression="NOF_INS">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "NOF_INS")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SLIP AMOUNT" SortExpression="SLIP_AMOUNT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SLIP_AMOUNT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RECOVERED AMOUNT1" SortExpression="RECOVERED_AMOUNT1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RECOVERED_AMOUNT1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CUS" SortExpression="SUB_CUS">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB_CUS")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CUSTOMER NAME1" SortExpression="SUB_CUSTOMER_NAME1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB_CUSTOMER_NAME1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO_CODE1" SortExpression="D_S_ADDTNL_INFO_CODE_1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDTNL_INFO_CODE_1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION1" SortExpression="D_S_ADDITIONAL_INFORMATION_1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDITIONAL_INFORMATION_1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE2" SortExpression="D_S_ADDTNL_INFO_CODE_2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDTNL_INFO_CODE_2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION2" SortExpression="D_S_ADDITIONAL_INFORMATION_2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDITIONAL_INFORMATION_2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE3" SortExpression="D_S_ADDTNL_INFO_CODE_3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDTNL_INFO_CODE_3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION3" SortExpression="D_S_ADDITIONAL_INFORMATION_3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDITIONAL_INFORMATION_3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE4" SortExpression="D_S_ADDTNL_INFO_CODE_4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDTNL_INFO_CODE_4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION4" SortExpression="D_S_ADDITIONAL_INFORMATION_4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDITIONAL_INFORMATION_4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDTNL INFO CODE5" SortExpression="D_S_ADDTNL_INFO_CODE_5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDTNL_INFO_CODE_5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DS ADDITIONAL INFORMATION5" SortExpression="D_S_ADDITIONAL_INFORMATION_5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "D_S_ADDITIONAL_INFORMATION_5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="IN SL" SortExpression="IN_SL">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "IN_SL")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INST NO" SortExpression="INST_NO">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INST_NO")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INST DATE" SortExpression="INST_DATE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INST_DATE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INSTRUMENT AMOUNT" SortExpression="INSTRUMENT_AMOUNT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INSTRUMENT_AMOUNT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Instrument Type" SortExpression="Instrument_Type">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Instrument_Type")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="ADJUSTED AMOUNT" SortExpression="ADJUSTED_AMOUNT">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "ADJUSTED_AMOUNT")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RECOVERED AMOUNT2" SortExpression="RECOVERED_AMOUNT2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RECOVERED_AMOUNT2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRN ON" SortExpression="DRN_ON">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRN_ON")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRAWN ON LOCATION" SortExpression="DRAWN_ON_LOCATION">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRAWN_ON_LOCATION")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRN BK" SortExpression="DRN_BK">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRN_BK")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRN BR" SortExpression="DRN_BR">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRN_BR")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CU" SortExpression="SUB_CU">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB_CU")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="SUB CUSTOMER NAME2" SortExpression="SUB_CUSTOMER_NAME2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "SUB_CUSTOMER_NAME2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DR COD" SortExpression="DR_COD">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DR_COD")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="DRAWER NAME" SortExpression="DRAWER_NAME">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DRAWER_NAME")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RTN" SortExpression="RTN">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RTN")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="RETURN REASON" SortExpression="RETURN_REASON">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "RETURN_REASON")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE1" SortExpression="INS_ADDTNL_INFO_CODE_1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDTNL_INFO_CODE_1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL NFORMATION1" SortExpression="INS_ADDITIONAL_NFORMATION_1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDITIONAL_NFORMATION_1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE2" SortExpression="INS_ADDTNL_INFO_CODE_2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDTNL_INFO_CODE_2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION2" SortExpression="INS_ADDITIONAL_INFORMATION_2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDITIONAL_INFORMATION_2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE3" SortExpression="INS_ADDTNL_INFO_CODE_3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDTNL_INFO_CODE_3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION3" SortExpression="INS_ADDITIONAL_NFORMATION_3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDITIONAL_NFORMATION_3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE4" SortExpression="INS_ADDTNL_INFO_CODE_4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDTNL_INFO_CODE_4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION4" SortExpression="INS_ADDITIONAL_INFORMATION_4">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDITIONAL_INFORMATION_4")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDTNL INFO CODE5" SortExpression="INS_ADDTNL_INFO_CODE_5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDTNL_INFO_CODE_5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="INS ADDITIONAL INFORMATION5" SortExpression="INS_ADDITIONAL_INFORMATION_5">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "INS_ADDITIONAL_INFORMATION_5")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REMARKS 1" SortExpression="REMARKS_1">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REMARKS_1")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REMARKS 2" SortExpression="REMARKS_2">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REMARKS_2")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="REMARKS 3" SortExpression="REMARKS_3">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "REMARKS_3")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="PICKUP POINT CODE" SortExpression="PICKUP_POINT_CODE">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "PICKUP_POINT_CODE")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Uploaded By" SortExpression="Uploadedby">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Uploadedby")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Uploaded On" Visible ="false"  SortExpression="UploadedOn">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblbranchname"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "UploadedOn")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
    </form>
</body>
</html>
