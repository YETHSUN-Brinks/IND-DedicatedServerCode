<%@ Page Language="VB" AutoEventWireup="false" CodeFile="BurialStopwisedetails.aspx.vb" Inherits="Burial_BurialStopwisedetails" %>
    <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="lblHeadingbranchdetails" runat="server" Font-Bold="true" Text=""
            CssClass="smlheading"></asp:Label><br />
        <br />
        <table>
            <tr>
           
                <td class="smlheading" width="15%">
                    Stop Name
                </td>
                <td class="smlheading" width="15%">
                    Bill to Customer
                </td>
                <td class="smlheading" width="15%">
                    Customer Name
                </td>
                <td class="smlheading" width="15%">
                    Branch Name
                </td>
               <%-- <td class="smlheading" width="15%">
                    Pickup Amount
                </td>
                <td class="smlheading" width="15%">
                    Deposit Amount
                </td>
                <td class="smlheading" width="15%">
                    Discr Amount
                </td>--%>
            </tr>
            <tr style ="height :15px"></tr>
           
            <tr>
                <td>
                <ajax:ToolkitScriptManager ID ="tsm1" runat ="server"  ></ajax:ToolkitScriptManager>
                    <asp:DropDownList ID="ddlStopName" Width ="200px" runat="server">
                    </asp:DropDownList>
                    <ajax:ListSearchExtender ID ="lseStopname" runat ="server" TargetControlID ="ddlStopName" PromptText ="Search Stop"
                     ></ajax:ListSearchExtender>
                </td>
                <td>
                    <asp:DropDownList ID="ddlBilltocustomer" Width ="200px" runat="server">
                    </asp:DropDownList>
                     <ajax:ListSearchExtender ID ="lseBilltocustomer" runat ="server" TargetControlID ="ddlBilltocustomer" PromptText ="Search Bill to Customer"
                     ></ajax:ListSearchExtender>
                </td>
                <td>
                    <asp:DropDownList ID="ddlCustomerName" Width ="200px" runat="server">
                    </asp:DropDownList>
                     <ajax:ListSearchExtender ID ="lseCustomername" runat ="server" TargetControlID ="ddlCustomerName" PromptText ="Search Customer"
                     ></ajax:ListSearchExtender>
                </td>
                <td>
                    <asp:DropDownList ID="ddlBranchName" Width ="200px" runat="server">
                    </asp:DropDownList>
                     <ajax:ListSearchExtender ID ="lseBranchname" runat ="server" TargetControlID ="ddlBranchName" PromptText ="Search Branch"
                     ></ajax:ListSearchExtender>
                </td>
                <%--<td>
                    <asp:TextBox ID="txtPickupamount" CssClass="fr2 " runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="txtDepositamount" CssClass="fr2 " runat="server"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="txtDiscamount" CssClass="fr2 " runat="server"></asp:TextBox>
                </td>--%>
                <td>
                    <asp:Button ID="btnSearch" runat="server" Text="Search" />
                </td>
            </tr>
        </table>
        <asp:GridView ID="gvStopwiseDetails" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee" AllowSorting ="true" OnSorting ="gvStopwiseDetails_OnSorting"
            OnRowDataBound="gvStopwiseDetails_OnRowDataBound" ShowFooter="true" BorderStyle="None"
            EnableViewState="True" AutoGenerateColumns="False" CellPadding="2" CellSpacing="0"
            BorderWidth="0 px" BorderColor="#ffffff" Font-Names="verdana">
            <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
            <PagerStyle CssClass="smlheading"></PagerStyle>
            <AlternatingRowStyle CssClass="grid-alternate-item" />
            <Columns>
                <asp:TemplateField>
                    <ItemTemplate>
                        <button type="button"  style="border: none; width: 19px; height: 19px; vertical-align :top ;" id="resultButton"
                            onclick="window.open('BurialDisplayPhoto.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.branchname")%>','','width=1000, height=700,top=70,left=200,resizable=1,scrollbars=1')">
                            <img alt="View" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;margin-left: 0px; vertical-align :top ;" /></button>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stop Id" SortExpression ="stopid">
                    <HeaderStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="grid-header"
                        Width="6%"></HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top"  CssClass="grid-first-item"
                        Width="6%"></ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopid")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Stop Name" SortExpression="stopname">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl2" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Bill To Customer" SortExpression="billtocustomer">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="18%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="18%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl3" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Customername" SortExpression="customername">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="17%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="17%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl4" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Service Type" SortExpression="Servicetype">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblServicetype" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Servicetype")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="PickUp Date" Visible ="false"  SortExpression="pickupdate">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="8%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblPickupdate" Visible ="false"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickupdate")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField >
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="9%" VerticalAlign="Middle"></HeaderStyle>
                    <HeaderTemplate>
                        <asp:Label ID="lblbranch" ForeColor="black" Font-Size ="Small"   Font-Bold ="false"  runat="server" Text="Branch Name"></asp:Label>
                    </HeaderTemplate>
                    
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblBranchName" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField >
                <asp:TemplateField>
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <HeaderTemplate>
                        <asp:Label ID="lblpick" ForeColor="black" Font-Size ="Small"   Font-Bold ="false"  runat="server" Text="Pick Amt"></asp:Label>
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblPickup" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickup")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField>
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <HeaderTemplate>
                        <asp:Label ID="lblphy" ForeColor="black" Font-Size ="Small"   Font-Bold ="false" runat="server" Text="PhyPickAmt"></asp:Label>
                    </HeaderTemplate>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblPhyPickup" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phypickupamount")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Depo Amt" SortExpression="deposit">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lbl8" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "deposit")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Actual deposit amt"   SortExpression="Actualdepositamt">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblActualdepositamt"   CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Actualdepositamt")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Discr Amt" Visible ="false"  SortExpression="discrepancyamount">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" ForeColor ="Red"  VerticalAlign="Top" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblDiscramt" Visible ="false"  CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "discrepancyamount")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="DayEnd" SortExpression="DayEnd">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="9%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblDayend" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DayEnd")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Remarks" SortExpression="remarks">
                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="30%" VerticalAlign="Middle">
                    </HeaderStyle>
                    <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="30%" CssClass="grid-first-item">
                    </ItemStyle>
                    <ItemTemplate>
                        <asp:Label ID="lblremarks" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "remarks")%>'
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>--%>
            </Columns>
        </asp:GridView>
  
    </div>
    </form>
</body>
</html>
