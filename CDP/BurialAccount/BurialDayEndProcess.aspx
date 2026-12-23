<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="BurialDayEndProcess.aspx.vb" Inherits="BASS.BurialDayEndProcess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Rule&nbsp;
        <script language="javascript" type="text/javascript">
            function divexpandcollapse(divname) {
                var div = document.getElementById(divname);
                document.getElementById('<%=hdnDivcallid.ClientID %>').value = divname;
                var img = document.getElementById('img' + divname);
                var hdnVisibleDivId = document.getElementById('<%=hdnVisibleDiv.ClientID %>')
                if (div != null) {
                    if (div.style.display == "none") {
                        div.style.display = "inline";
                        if (hdnVisibleDivId != null) {
                            hdnVisibleDivId.value = "1"
                        }
                        img.src = "../Images/minus1.png";
                    } else {
                        div.style.display = "none";
                        img.src = "../Images/plus1.png";
                        if (hdnVisibleDivId != null) {
                            hdnVisibleDivId.value = "0"
                        }
                    }
                }
                else {
                    if (hdnVisibleDivId != null) {
                        hdnVisibleDivId.value = "0"
                    }
                }
            }
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td>
                <table>
                    <tr>
                        <%--  <td class="smlheading" width="15%">
                            Bill To Customer
                        </td>--%>
                        <td class="smlheading" width="15%">
                            Transaction Date
                        </td>
                        <td class="smlheading" width="15%">
                            Flag
                        </td>
                    </tr>
                    <tr>
                        <%--  <td>
                            <asp:DropDownList ID="ddlBilltocustomer" runat="server">
                            </asp:DropDownList>
                        </td>--%>
                        <td>
                            <asp:TextBox ID="txtTransactionDate" CssClass="fr2 " runat="server"></asp:TextBox>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlFlag" runat="server">
                                <asp:ListItem Text="Day End Process Pending" Value="Pending"></asp:ListItem>
                                <%--<asp:ListItem Text="Day End Process Complete without Approved" Value="Completed"></asp:ListItem>--%>
                                <asp:ListItem Text="Day End Process Complete with Approved" Value="Completed"></asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" />
                            <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter proper date Ex. dd/mm/yyyy" ControlToValidate="txtTransactionDate"
                                ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="height: 250px; width: 100%;" valign="top">
                <asp:Label ID="lblTitleParentGriddayendprocess" class="smlheading"   Style="margin-left: 350px ;  font-weight:bold " runat="server"
                    Text="All India Pickup Deposit Summary"></asp:Label>
                <div>
                    <%--  <table style ="margin-left :170px;">
                        <tr>
                            <td style ="width :272px; text-align :center; color :black; font-weight :bold  " class ="smlHeading ">
                                Pickup
                            </td>
                             <td style ="width :320px;text-align :center; color :black;font-weight :bold" class ="smlHeading ">
                                Deposit
                            </td>
                             <td style ="width :200px;text-align :center;color :black;font-weight :bold" class ="smlHeading ">
                                Discripancy
                            </td>
                        </tr>
                    </table>--%>
                    <%--<table width="100%" style="margin-left: 0px;">
                        <tr style="background-color: #8caee1">
                            <td style="width: 14%; text-align: center; border-color: Black; border-width: 1;
                                color: black; font-weight: bold" class="smlHeading ">
                            </td>
                            <td style="width: 23%; text-align: center; border-color: Black; border-width: 1;
                                color: black; font-weight: bold" class="smlHeading ">
                                Pickup
                            </td>
                            <td style="width: 24%; text-align: center; border-color: Black; border-width: 1;
                                color: black; font-weight: bold" class="smlHeading ">
                                Deposit
                            </td>
                            <td style="width: 16%; text-align: center; color: black; border-width: 1; border-color: Black;
                                font-weight: bold" class="smlHeading ">
                                Discripancy
                            </td>
                            <td style="width: 27%; text-align: center; color: black; border-width: 1; border-color: Black;
                                font-weight: bold" class="smlHeading ">
                                
                            </td>
                        </tr>
                    </table>--%>
                    <asp:GridView ID="gvBurialdayendprocess" runat="server" Width="100%" DataKeyNames="transdate" OnRowCreated ="gvBurialdayendprocess_OnRowCreated"
                        OnSorting="gvBurialdayendprocess_OnSorting" HeaderStyle-BackColor="#eeeeee" AllowSorting="true"
                        EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                        BorderWidth="0 px" PageSize="10" OnPageIndexChanging="gvBurialdayendprocess_OnPageIndexChanging"
                        OnRowDataBound="gvBurialdayendprocess_OnRowDataBound" Font-Names="verdana" OnRowCommand="gvBurialdayendprocess_OnRowCommand"
                        BorderColor="#ffffff" AllowPaging="True">
                        <HeaderStyle BorderColor="Black" Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                        <PagerStyle CssClass="smlheading"></PagerStyle>
                        <AlternatingRowStyle BorderStyle="None" BorderWidth="0px" CssClass="grid-alternate-item" />
                        <Columns>
                            <asp:TemplateField>
                                <HeaderStyle Width="1%" VerticalAlign="Top" />
                                <ItemStyle Width="1%" VerticalAlign="Top" />
                                <ItemTemplate>
                                    <a style="vertical-align: top" id="link" href="JavaScript:divexpandcollapse('div<%# Eval("transdate") %>');">
                                        <img id="imgdiv<%# Eval("transdate") %>" style="vertical-align: top" width="15px"
                                            border="0" src="../Images/plus1.png" />
                                    </a>
                                    <%--  <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../images/approve.gif"
                                        AlternateText="Add" CommandName="Add" CausesValidation="False" ID="cmdAdd"></asp:ImageButton>
                                    <button type="button" style="border: none;" id="resultButton1" onclick="window.open('BurialStopwisedetails.aspx?TransdatePickup=<%#DataBinder.Eval(Container, "DataItem.transdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                        <img alt="Pickup" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                            margin-left: 5px;" /></button>
                                    <button type="button" style="border: none;" id="resultButton2" onclick="window.open('BurialStopwisedetails.aspx?TransdateDeposit=<%#DataBinder.Eval(Container, "DataItem.transdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                        <img alt="Deposit" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                            margin-left: 5px;" /></button>--%>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderStyle Width="1%" HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle Width="1%" CssClass="grid-edit-column" VerticalAlign="Top"></ItemStyle>
                                <ItemTemplate>
                                    <asp:ImageButton runat="server" OnClientClick="return confirm('Are you sure want to rollback day end process');"
                                        CommandArgument='<%#Bind("transdate") %>' Style="vertical-align: top" EnableViewState="true"
                                        ImageUrl="../images/Rollback.gif" AlternateText="Rollback" CommandName="Rollback"
                                        CausesValidation="False" ID="imgbtnRollback"></asp:ImageButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="Center" Width="1%" CssClass="grid-header"></HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="1%" VerticalAlign="Top"></ItemStyle>
                                <ItemTemplate>
                                    <asp:ImageButton runat="server" OnClientClick="return confirm('Are you sure want to day end process');"
                                        Style="display: block" EnableViewState="true" ImageUrl="../images/approve.gif"
                                        AlternateText="Add" CommandName="Add" CausesValidation="False" ID="cmdAdd"></asp:ImageButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="Center" Width="1%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="1%" VerticalAlign="Top"></ItemStyle>
                                <ItemTemplate>
                                    <button type="button" style="border: none;" id="resultButton1" onclick="window.open('BurialStopwisedetails.aspx?TransdatePickup=<%#DataBinder.Eval(Container, "DataItem.transdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                        <img alt="Pickup" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                            margin-left: 5px;" /></button>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="Center" Width="1%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle CssClass="grid-edit-column" Width="1%" VerticalAlign="Top"></ItemStyle>
                                <ItemTemplate>
                                    <button type="button" style="border: none;" id="resultButton2" onclick="window.open('BurialStopwisedetails.aspx?TransdateDeposit=<%#DataBinder.Eval(Container, "DataItem.transdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                        <img alt="Deposit" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                            margin-left: 5px;" /></button>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Trans Date" SortExpression="transdate">
                                <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                    Width="6%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtransdate"  EnableViewState="true" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "transdate")%>'
                                        CausesValidation="false" CommandArgument='<%# Bind("transdate") %>' CommandName="transdate"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Dep.Slip" SortExpression="pickupamount">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="7%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblpickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickupamount")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actual Amt." SortExpression="Phypickupamount">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="9%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblPhypickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phypickupamount")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Discr" SortExpression="PhyPickupDiscr">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="4%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblPhypickupdiscramount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "PhyPickupDiscr")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Discr.Ent" SortExpression="PhydiscrepancyamountEntered">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblPhypickupdiscramountentered" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "PhydiscrepancyamountEntered")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Amount" SortExpression="depositamount">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="7%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lbldepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "depositamount")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Actual Amt" SortExpression="Actualdepositamt">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="9%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblActualdepositamt" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Actualdepositamt")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Discr." SortExpression="Deposit_Discr">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositdiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Deposit_Discr")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Discr.Ent" SortExpression="depositdiscrepancyamount">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblDepositdiscrepancyamountEntered" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "depositdiscrepancyamount")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Consolidate" Visible ="false"  SortExpression="consolidatedDiscrepancy">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblconsolidatedDiscrepancy" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "consolidatedDiscrepancy")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total" SortExpression="Complete_Discr">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblTotaldiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Complete_Discr")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Pending" SortExpression="Pending_Descr_amt">
                                <HeaderStyle HorizontalAlign="left"  BorderWidth="1px" BorderStyle="Solid"
                                    CssClass="grid-header" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblPendingdiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Pending_Descr_amt")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Bank Amt" SortExpression="statementamount">
                                <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                    Width="9%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblstatementamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statementamount")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remarks" SortExpression="remarks">
                                <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                    Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="14%" CssClass="grid-first-item">
                                </ItemStyle>
                                <ItemTemplate>
                                    <asp:Label ID="lblremarks" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "remarks")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="1%" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="1%" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:LinkButton ID="lbisAllowToDayEnd" Visible="false" runat="server" Text='isAllowToDayEnd'
                                        CausesValidation="false" CommandArgument="ibisAllowToDayEnd" CommandName="isAllowToDayEnd"></asp:LinkButton>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblisAllowToDayEnd" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isAllowToDayEnd")%>'
                                        runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <tr>
                                        <td colspan="100%">
                                            <div id="div<%# Eval("transdate") %>" style="display: none; position: relative; left: 70px;
                                                overflow: auto">
                                                <asp:Label ID="lblTitleChildGriddayendprocess" class="smlHeading" Style="margin-left: 200px ; font-weight:bold " runat="server"
                                                    Text="By Billing Customer Pickup & Deposit Summary"></asp:Label>
                                                <asp:GridView ID="gvChildGrid" runat="server" AutoGenerateColumns="false" ShowFooter="true"
                                                    GridLines="Both" OnRowCommand="gvChildGrid_OnRowCommand" BorderStyle="None" Font-Names="verdana"
                                                    BorderWidth="0 px" BorderColor="#ffffff" EnableViewState="True" HeaderStyle-BackColor="#eeeeee"
                                                    Width="90%">
                                                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header" />
                                                    <PagerStyle CssClass="smlheading"></PagerStyle>
                                                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" Width="25%" CssClass="grid-header" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="left" Width="25%" VerticalAlign="Top" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="label1" runat="server" CssClass="smlheading" Text="Billing Customer"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                                <%-- <asp:LinkButton ID="lbbilltocustomer" runat="server" Text='Billing Customer' CausesValidation="false"
                                                                    OnClick="SortMe" CommandArgument="ibbilltocustomer" CommandName="billtocustomer"></asp:LinkButton>
                                                                <asp:ImageButton ID="ibbilltocustomer" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                    OnClick="SortMe" Visible="false" CommandArgument="ibbilltocustomer" CommandName="billtocustomer"
                                                                    CausesValidation="False"></asp:ImageButton>--%>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lbbilltocustomer" EnableViewState="true" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                                                    CommandArgument='<%# Bind("billtocustomer") %>' CommandName="billtocustomer"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel2" runat="server" CssClass="smlheading" Text="Pickup Amt. By Dep.Slip"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblpickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickupamount")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel3" runat="server" CssClass="smlheading" Text="Actual Pickup Amt."
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPhypickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phypickupamount")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="4%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel4" runat="server" CssClass="smlheading" Text="Pickup Discr."
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDiscr" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Discr")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel5" runat="server" CssClass="smlheading" Text="Pickup Discr. Entered"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPhypickupdiscramount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phydiscrepancyamount")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel6" runat="server" CssClass="smlheading" Text="Deposit Amt" Font-Bold="false"
                                                                    ForeColor="Black"></asp:Label>
                                                                <%-- <asp:LinkButton ID="lbdepositamount" runat="server" Text='Deposit Amount' CausesValidation="false"
                                                                    OnClick="SortMe" CommandArgument="ibdepositamount" CommandName="depositeamount"></asp:LinkButton>
                                                                <asp:ImageButton ID="ibdepositamount" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                    OnClick="SortMe" Visible="false" CommandArgument="ibdepositamount" CommandName="depositeamount"
                                                                    CausesValidation="False"></asp:ImageButton>--%>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbldepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "depositamount")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="9%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel7" runat="server" CssClass="smlheading" Text="Actual Dep. Amt"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblActualdepositamt" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Actualdepositamt")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel8" runat="server" CssClass="smlheading" Text="Deposit Discr."
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbldiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Deposit_Discr")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="15%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="right" VerticalAlign="Top" Width="15%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel9" runat="server" CssClass="smlheading" Text="DepoDiscr.Ent"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbldiscrepancyamountEntered" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depositdiscramount")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel10" runat="server" CssClass="smlheading" Text="Bank Amount"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblstatementamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statementamount")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField Visible ="false" >
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="5%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel11" runat="server" CssClass="smlheading" Text="Consolidate Discr."
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblconsolidatedDiscrepancy" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "consolidatedDiscrepancy")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lblPending" runat="server" CssClass="smlheading" Text="Pending Discr"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPendingdiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Pending_Descr_amt")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel12" runat="server" CssClass="smlheading" Text="Total Discr"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                            </HeaderTemplate>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblTotaldiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Complete_Discr")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField>
                                                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                                                            </HeaderStyle>
                                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                                            </ItemStyle>
                                                            <HeaderTemplate>
                                                                <asp:Label ID="lablel13" runat="server" Visible="false" CssClass="smlheading" Text="Trans Date"
                                                                    Font-Bold="false" ForeColor="Black"></asp:Label>
                                                                <%-- <asp:LinkButton ID="lbtransdate" Visible="false" runat="server" Text='Trans Date'
                                                                    CausesValidation="false" OnClick="SortMe" CommandArgument="ibtransdate" CommandName="transdate"></asp:LinkButton>
                                                                <asp:ImageButton ID="ibtransdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                                    OnClick="SortMe" Visible="false" CommandArgument="ibtransdate" CommandName="transdate"
                                                                    CausesValidation="False"></asp:ImageButton>--%>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbltransdate" Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "transdate")%>'
                                                                    runat="server" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </td>
        </tr>
        <tr>
            <td>
                <hr style="color: Black" />
            </td>
        </tr>
        <tr>
            <td>
                <table width="100%">
                    <tr>
                        <td style="height: 250px;" valign="top">
                            <asp:Label ID="lblHeadingbranchdetails" runat="server" Font-Bold="true" Text="Branch wise pickup,deposit & discrepancy amount details"
                                CssClass="smlheading"></asp:Label>
                            <asp:GridView ID="gvBranchDetails" runat="server" Width="95%" HeaderStyle-BackColor="#eeeeee"
                                OnRowDataBound="gvBranchDetails_OnRowDataBound" PageSize="7" OnPageIndexChanging="gvBranchDetails_OnPageIndexChanging"
                                EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                                CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" BorderColor="#ffffff"
                                AllowPaging="True" AllowSorting="true" OnSorting="gvBranchDetails_OnSorting">
                                <HeaderStyle BorderColor="Black" Font-Bold="True" Width="80px" CssClass="grid-header">
                                </HeaderStyle>
                                <PagerStyle CssClass="smlheading"></PagerStyle>
                                <AlternatingRowStyle CssClass="grid-alternate-item" />
                                <Columns>
                                    <%--<asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                                        <ItemTemplate>
                                            <button type="button" style="border: none;" id="resultButton" onclick="window.open('BurialDisplayPhoto.aspx?ID=<%#DataBinder.Eval(Container, "DataItem.branchname")%>','','width=1000, height=700,top=70,left=200,resizable=1,scrollbars=1')">
                                                <img alt="View" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                                    margin-left: 5px;" /></button>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="5%" CssClass="grid-header">
                                        </HeaderStyle>
                                        <ItemStyle CssClass="grid-edit-column" VerticalAlign="Top" Width="5%"></ItemStyle>
                                        <ItemTemplate>
                                            <button type="button" style="border: none;" id="resultButton3" onclick="window.open('BurialStopwisedetails.aspx?BranchnamePick=<%#DataBinder.Eval(Container, "DataItem.branchid")%>&TransdateBranchpick=<%#DataBinder.Eval(Container, "DataItem.pickupdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                                <img alt="Pickup" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                                    margin-left: 5px;" /></button>
                                            <button type="button" style="border: none;" id="resultButton4" onclick="window.open('BurialStopwisedetails.aspx?BranchnameDeposit=<%#DataBinder.Eval(Container, "DataItem.branchid")%>&TransdateBranchdeposit=<%#DataBinder.Eval(Container, "DataItem.pickupdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                                <img alt="Deposit" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                                    margin-left: 5px;" /></button>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="Center" VerticalAlign ="Top" Width="5%" CssClass="grid-header" >
                                        </HeaderStyle>
                                        <ItemStyle CssClass="grid-edit-column"  VerticalAlign ="Top" Width="5%"></ItemStyle>
                                        <ItemTemplate>
                                            <button type="button" style="border: none;" id="resultButton2" onclick="window.open('BurialStopwisedetails.aspx?BranchnameDeposit=<%#DataBinder.Eval(Container, "DataItem.branchid")%>&TransdateBranchdeposit=<%#DataBinder.Eval(Container, "DataItem.pickupdate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                                <img alt="Deposit" src="../Images/icon_detail.gif" style="cursor: pointer; cursor: hand;
                                                    margin-left: 5px;" /></button>
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField HeaderText="Branch" SortExpression="branchname">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="15%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Dep.Slip" SortExpression="pickup">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="12%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="12%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblpickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "pickup")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ActualAmt." SortExpression="Phypickupamount">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPhypickupamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phypickupamount")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Discr." SortExpression="Discr">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="4%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="4%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDiscr" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Discr")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Discr.Ent" SortExpression="Phydiscrepancyamount">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="12%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="12%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPhypickupdiscramount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Phydiscrepancyamount")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Amount" SortExpression="deposit">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="13%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lbldepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "deposit")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="ActualAmt" SortExpression="Actualdepositamt">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblActualdepositamt" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Actualdepositamt")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Discr." SortExpression="Deposit_Discr">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="5%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDepositdiscrepancyamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Deposit_Discr")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Discr.Ent" SortExpression="Depositdiscramount">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDepositdiscramountEntered" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Depositdiscramount")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Consolidate" Visible ="false"  SortExpression="consolidatedDiscrepancy">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblconsolidatedDiscrepancy" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "consolidatedDiscrepancy")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Pending" SortExpression="Pending_Descr_amt">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblPendingdiscramount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Pending_Descr_amt")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Total" SortExpression="Complete_Discr">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="10%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblTotaldiscramount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "Complete_Discr")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="DayEnd" SortExpression="DayEnd">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="9%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="Right" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDayend" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DayEnd")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Remarks" SortExpression="remarks">
                                        <HeaderStyle HorizontalAlign="left" BorderWidth="1px" BorderStyle="Solid" CssClass="grid-header"
                                            Width="30%" VerticalAlign="Middle"></HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="30%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <ItemTemplate>
                                            <asp:Label ID="lblremarks" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "remarks")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                        <td style="height: 250px;" valign="top">
                            <asp:Label ID="lblHeadingburialcash" runat="server" Font-Bold="true" Text="Burial cash - bank deposit"
                                CssClass="smlheading"></asp:Label>
                            <asp:GridView ID="gvBurialcashdeposit" runat="server" Width="98%" HeaderStyle-BackColor="#eeeeee"
                                OnRowDataBound="gvBurialcashdeposit_OnRowDataBound" EnableViewState="True" ShowFooter="true"
                                AutoGenerateColumns="False" BorderStyle="None" CellSpacing="0" Font-Names="verdana"
                                BorderWidth="0 px" AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                                <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                                <PagerStyle CssClass="smlheading"></PagerStyle>
                                <AlternatingRowStyle CssClass="grid-alternate-item" />
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                                        <ItemTemplate>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <HeaderTemplate>
                                            <asp:Label ID="lablel1" runat="server" CssClass="smlheading" Text="Deposit Date"
                                                Font-Bold="false" ForeColor="Black"></asp:Label>
                                            <%--<asp:LinkButton ID="lbDepositeDate" runat="server" Text='Deposite Date' CausesValidation="true"
                                                CommandArgument="ibDepositeDate" CommandName="DepositeDate"></asp:LinkButton>
                                            <asp:ImageButton ID="ibDepositeDate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                Visible="false" CommandArgument="ibbranchname" CommandName="DepositeDate" CausesValidation="False">
                                            </asp:ImageButton>--%>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDepositeDate" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DepositeDate")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <HeaderTemplate>
                                            <asp:Label ID="lablel4" runat="server" CssClass="smlheading" Text="Deposit Amt" Font-Bold="false"
                                                ForeColor="Black"></asp:Label>
                                            <%-- <asp:LinkButton ID="lbamount" runat="server" Text='Pickup Amount' CausesValidation="false"
                                                CommandArgument="ibamount" CommandName="customername"></asp:LinkButton>
                                            <asp:ImageButton ID="ibamount" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                Visible="false" CommandArgument="ibamount" CommandName="amount" CausesValidation="False">
                                            </asp:ImageButton>--%>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDepositamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "deposit")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <HeaderTemplate>
                                            <asp:Label ID="lablel2" runat="server" CssClass="smlheading" Text="Bank Amt" Font-Bold="false"
                                                ForeColor="Black"></asp:Label>
                                            <%-- <asp:LinkButton ID="lbamount" runat="server" Text='Pickup Amount' CausesValidation="false"
                                                CommandArgument="ibamount" CommandName="customername"></asp:LinkButton>
                                            <asp:ImageButton ID="ibamount" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                Visible="false" CommandArgument="ibamount" CommandName="amount" CausesValidation="False">
                                            </asp:ImageButton>--%>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblamount" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "bankamount")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <%--<asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="20%" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="20%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <HeaderTemplate>
                                            <asp:Label ID="lablel3" runat="server" CssClass="smlheading" Text="Bank Name" Font-Bold="false"
                                                ForeColor="Black"></asp:Label>
                                           
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblbankname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "bankname")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>--%>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="9%" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="5%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <HeaderTemplate>
                                            <asp:Label ID="lablel13" runat="server" CssClass="smlheading" Text="DayEnd" Font-Bold="false"
                                                ForeColor="Black"></asp:Label>
                                            <%--<asp:LinkButton ID="lbbankname" runat="server" Text='Bank Name' CausesValidation="false"
                                                CommandArgument="ibbankname" CommandName="bankname"></asp:LinkButton>
                                            <asp:ImageButton ID="ibbankname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                Visible="false" CommandArgument="ibbankname" CommandName="bankname" CausesValidation="False">
                                            </asp:ImageButton>--%>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblDayend" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "DayEnd")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="30%" VerticalAlign="Middle">
                                        </HeaderStyle>
                                        <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="30%" CssClass="grid-first-item">
                                        </ItemStyle>
                                        <HeaderTemplate>
                                            <asp:Label ID="lblRemark" runat="server" CssClass="smlheading" Text="Remarks" Font-Bold="false"
                                                ForeColor="Black"></asp:Label>
                                            <%--<asp:LinkButton ID="lbbankname" runat="server" Text='Bank Name' CausesValidation="false"
                                                CommandArgument="ibbankname" CommandName="bankname"></asp:LinkButton>
                                            <asp:ImageButton ID="ibbankname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                                Visible="false" CommandArgument="ibbankname" CommandName="bankname" CausesValidation="False">
                                            </asp:ImageButton>--%>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="lblremarks" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "remarks")%>'
                                                runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hdnBilltocustomername" runat="server" Value="0" />
    <asp:HiddenField ID="hdnBilltocustomerid" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTransdate" runat="server" Value="0" />
    <asp:HiddenField ID="hdnDivcallid" runat="server" Value="" />
    <asp:HiddenField ID="hdnVisibleDiv" runat="server" Value="0" />
    <asp:HiddenField ID="hdnIsvisiblebtnadd" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTransdatebtnadd" runat="server" Value="0" />
    <asp:HiddenField ID="hdnIsvisiblerollback" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTransdaterollback" runat="server" Value="0" />
</asp:Content>
