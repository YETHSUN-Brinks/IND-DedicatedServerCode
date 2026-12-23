<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="BurialBankStatement.aspx.vb" Inherits="BASS.BurialBankStatement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Burial Account&nbsp;
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Burial Bank
    Statement&nbsp;
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table>
        <tr>
            <td class="smlheading" valign="top" width="7%">
                Deposit Date
            </td>
            <td class="smlheading" valign="top" width="7%">
                Amount
            </td>
            <td class="smlheading" valign="top" width="10%">
                Brinks Branch
            </td>
            <td class="smlheading" valign="top" width="10%">
                Bank Name
            </td>
            <td class="smlheading" valign="top" width="10%">
                Sol ID
            </td>
            <td class="smlheading" valign="top" width="10%">
                Account No
            </td>
        </tr>
        <tr>
            <td>
                <asp:TextBox ID="txtDepositdate" runat="server" Width="100px" CssClass="fr2 "></asp:TextBox>
            </td>
            <td>
                <asp:TextBox ID="txtAmt" runat="server" Width="100px" CssClass="fr2 "></asp:TextBox>
            </td>
            <td>
                <asp:DropDownList ID="ddlBrinksbranch" Width="150px" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlBrinksbranch_OnSelectedIndexChanged">
                </asp:DropDownList>
            </td>
            <td>
                <asp:DropDownList ID="ddlBankname" OnSelectedIndexChanged="ddlBankname_OnSelectedIndexChanged"
                    AutoPostBack="true" Width="150px" runat="server">
                </asp:DropDownList>
            </td>
            <td>
                <asp:DropDownList ID="ddlSoleid" Width="130px" runat="server">
                </asp:DropDownList>
            </td>
            <td>
                <asp:DropDownList ID="ddlAccountno" Width="100px" runat="server">
                </asp:DropDownList>
            </td>
            <td>
                <asp:Button ID="btnSearch" runat="server" Text="Search" />
            </td>
            <td>
                <asp:Button ID="btnExcelUpload" runat="server" Text="Excel Upload" />
            </td>
            <td>
                <asp:Button ID="btnExporttoexcel" runat="server" Text="Export To Excel" OnClick="btnExporttoexcel_OnClick" />
            </td>
        </tr>
        <tr>
            <td colspan="5">
                <asp:RegularExpressionValidator ID="revsdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper date Ex. dd/mm/yyyy" ControlToValidate="txtDepositdate"
                    ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                <asp:RegularExpressionValidator ID="rgx" CssClass="normalTextSmaller" ControlToValidate="txtAmt"
                    runat="server" ErrorMessage="Please enter only number upto 10 digit & only 2 digit allow after decimal point "
                    Display="Dynamic" ValidationExpression="^[0-9]{0,10}(\.[0-9]{1,2})?$"></asp:RegularExpressionValidator>
            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
        <tr>
            <td valign="top">
                <asp:GridView ID="gvBankStatementdetails" Width="100%" EmptyDataText="No Records Found"
                    OnRowCommand="gvBankStatementdetails_OnRowCommand" OnRowDataBound="gvBankStatementdetails_OnRowDataBound"
                    OnSorting="gvBankStatementdetails_OnSorting" OnPageIndexChanging="gvBankStatementdetails_OnPageIndexChanging"
                    runat="server" AutoGenerateColumns="false" CellSpacing="0" HeaderStyle-BackColor="#eeeeee"
                    PagerStyle-Mode="NumericPages" CellPadding="2" Font-Names="verdana" PageSize="10"
                    BorderWidth="1px" AllowSorting="true" AllowPaging="true">
                    <HeaderStyle Font-Bold="false" ForeColor="Black" CssClass="smlheading" Font-Size="Smaller"
                        Width="80px"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                    <Columns>
                        <asp:TemplateField HeaderText="Errors" SortExpression="Errors">
                            <HeaderStyle HorizontalAlign="Center" Width="5%" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="5%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink ID="hladd" Visible='<%#Session("IsAddAllowed")%>' AccessKey="A" runat="server"
                                    NavigateUrl="~/BurialAccount/BurialbankstatementEnterdata.aspx" ImageUrl="../images/new.gif"></asp:HyperLink>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:ImageButton ID="imgbtnEdit" Visible='<%#Session("IsEditAllowed")%>' CommandName="Vw"
                                    CommandArgument='<%#Bind("BurialbankstatementdetailsId") %>' runat="server" ImageAlign="Middle"
                                    ImageUrl="~/Images/icon-pencil.gif" />
                                <asp:ImageButton ID="imgbtnDelete" CommandName="DEL" Visible='<%#Session("IsDeleteAllowed")%>'
                                    OnClientClick="return confirm('Are you sure to delete?');" CommandArgument='<%#Bind("BurialbankstatementdetailsId") %>'
                                    runat="server" ImageAlign="Middle" ImageUrl="~/Images/icon-delete.gif" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Dep_date" HeaderText="Dep Date" SortExpression="Dep_date"
                            ItemStyle-CssClass="normaltextsmaller " DataFormatString="{0:dd-MM-yyyy}" />
                        <asp:BoundField DataField="Depost_Branch" HeaderText="Sol ID" SortExpression="Depost_Branch"
                            ItemStyle-CssClass="normaltextsmaller " />
                        <asp:BoundField DataField="LOCATION_NAME" HeaderText="Deposit To Branch" SortExpression="LOCATION_NAME"
                            ItemStyle-CssClass="normaltextsmaller " />
                        <asp:BoundField DataField="SLIP_AMOUNT" HeaderText="Dep Amount" SortExpression="SLIP_AMOUNT"
                            ItemStyle-CssClass="normaltextsmaller " />
                        <asp:BoundField DataField="bankname" HeaderText="Brinks Bank" SortExpression="bankname"
                            ItemStyle-CssClass="normaltextsmaller " />
                        <asp:BoundField DataField="accountnumber" HeaderText="Account No" SortExpression="accountnumber"
                            ItemStyle-CssClass="normaltextsmaller " />
                        <asp:BoundField DataField="branchname" HeaderText="Brinks Branch" SortExpression="branchname"
                            ItemStyle-CssClass="normaltextsmaller " />
                        <asp:BoundField DataField="branchid" HeaderText="Brinks BranchId" Visible ="false"  SortExpression="branchid"
                            ItemStyle-CssClass="normaltextsmaller " />
                    </Columns>
                </asp:GridView>
                <%-- <asp:GridView ID="gvBankStatement" Width="80%" OnRowCommand="gvBankStatement_OnRowCommand"
                    EmptyDataText="No Records Found" runat="server" AutoGenerateColumns="false" CellSpacing="0"
                    HeaderStyle-BackColor="#eeeeee" PagerStyle-Mode="NumericPages" OnPageIndexChanging="gvBankStatement_OnPageIndexChanging"
                    CellPadding="2" Font-Names="verdana" PageSize="25" BorderWidth="1px" BorderColor="Black"
                    AllowSorting="true" OnSorting="gvBankStatement_OnSorting" AllowPaging="true">
                    <HeaderStyle Font-Bold="false" ForeColor="Black" CssClass="smlheading" Font-Size="Smaller"
                        Width="80px"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingRowStyle CssClass="grid-alternate-item" />
                    <Columns>
                      
                        <asp:TemplateField>
                            <ItemTemplate>
                                <button type="button" style="border: none;" id="btnBurialstatementdetailsbydate"
                                    onclick="window.open('Burialbankstatementdetailsbydate.aspx?Depositedate=<%#DataBinder.Eval(Container, "DataItem.DepositeDate")%>','','width=1300, height=700,top=70,left=50,resizable=1,scrollbars=1')">
                                    <img alt="Burial Statement Details" src="../Images/icon_detail.gif" style="cursor: pointer;
                                        cursor: hand; margin-left: 5px;" /></button>
                            </ItemTemplate>
                        </asp:TemplateField>
                  
                        <asp:BoundField DataField="DepositeDate" DataFormatString="{0:dd/MM/yyyy}" HeaderText="Deposit Date"
                            ItemStyle-CssClass="normaltextsmaller " SortExpression="DepositeDate" />
                     
                        <asp:BoundField DataField="amount" HeaderText="Amount" ItemStyle-CssClass="normaltextsmaller "
                            SortExpression="amount" />
                        <asp:BoundField DataField="remarks" HeaderText="Remarks" ItemStyle-CssClass="normaltextsmaller "
                            SortExpression="remarks" />
                    </Columns>
                </asp:GridView>--%>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hdnBankstatementid" runat="server" Value="0" />
</asp:Content>
