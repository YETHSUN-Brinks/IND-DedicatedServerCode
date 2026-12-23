<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true"
    CodeFile="UploadStopCashLimit.aspx.cs" Inherits="management_cit_STOPS_UploadStopCashLimit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="/../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../../images/arrow1.gif" border="0"><font face="arial"
                size="1">&nbsp; E-Master &nbsp;<img alt="" hspace="0" src="../../../images/arrow1.gif"
                    border="0"><font face="arial" size="1">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0"
                        src="../../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp; Upload
                            Cashlimit </font></font></font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table border="0" cellpadding="0" cellspacing="0" style="width: 100%" class="tan-border">
        <tr>
        </tr>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3" style="margin-top: 15px;">
                <asp:Label ID="Label5" runat="server">You are Uploading Stop Cashlimit </asp:Label>
            </td>
        </tr>
    </table>
    <table style="margin-top: 0px; width: 100%; height: 80px;" cellpadding="10" class="tan-border">
        <%--<tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="5">
                <asp:Label ID="Label2" runat="server">You are Uploading Stop Cashlimit </asp:Label>
            </td>
        </tr>--%>
        <tr>
            <td style="width: 15%" valign="middle">
                <asp:Label ID="Label2" runat="server" Text="Upload Excel File :" Font-Size="13px"
                    Font-Names="Cambria" Font-Bold="true"></asp:Label>
                <%--<h5 style="font-weight: 400; font-size: small">
                    Upload Excel File :
                </h5>--%>
            </td>
            <td style="width: 20%">
                <asp:FileUpload ID="txtFilePath" Width="250px" runat="server" Height="25px" />
            </td>
            <td style="width: 20%">
                <asp:Button ID="btnUpload" runat="server" Text="Upload" CssClass=" btn btn-primary"
                    Width="105px" Height="25px" ToolTip="Upload File" OnClick="btnUpload_Click" />
            </td>
        </tr>
        <tr>
            <td colspan="6">
                <asp:Label ID="Lblmsg" runat="server" Text="" Font-Size="13px" Font-Names="Cambria"
                    Font-Bold="true" ForeColor="Red"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="LblTotalRecord" runat="server" Text="" Font-Size="13" Font-Names="Cambria"
                    Font-Bold="true"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblNonProblematicRecord" runat="server" Text="" Font-Size="13" Font-Names="Cambria"
                    Font-Bold="true"></asp:Label>
            </td>
            <td>
                <asp:Label ID="LblproblematicRecord" runat="server" Text="" Font-Size="13" Font-Names="Cambria"
                    Font-Bold="true"></asp:Label>
            </td>
        </tr>
        <tr>
        </tr>
        <tr>
        </tr>
        <tr>
        </tr>
        <tr>
        </tr>
    </table>
    <div style="margin-left: 0px" class="tan-border">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <Triggers>
                <asp:PostBackTrigger ControlID="btnUpload" />
            </Triggers>
            <ContentTemplate>
                <asp:GridView ID="grvExcelData" runat="server" SkinID="gvSkin" AllowSorting="True"
                    Font-Size="12px" AutoGenerateColumns="False" BackColor="White" BorderColor="#999999"
                    Width="1100px" BorderStyle="Solid" BorderWidth="1px" CellPadding="3" GridLines="Vertical"
                    Font-Names="Arial">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr No.">
                            <ItemTemplate>
                                <asp:Label ID="lblSRNO" runat="server" Text='<%#Container.DataItemIndex+1 %>' ForeColor='<%#(Convert.ToString(Eval("Problem"))== "No Problem")?System.Drawing.Color.Green : System.Drawing.Color.Red %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ErrorMessage">
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("Problem") %>' ForeColor='<%#(Convert.ToString(Eval("Problem"))== "No Problem")?System.Drawing.Color.Green : System.Drawing.Color.Red %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle ForeColor="Red" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stop Name">
                            <ItemTemplate>
                                <asp:Label ID="Lblcustatmnumber" runat="server" Text='<%# Bind("Stopname") %>' ForeColor='<%#(Convert.ToString(Eval("Problem"))== "No Problem")?System.Drawing.Color.Green : System.Drawing.Color.Red %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Effective From">
                            <ItemTemplate>
                                <asp:Label ID="LblinquiryIntimationdate" runat="server" Text='<%# Bind("FromDate") %>'
                                    ForeColor='<%#(Convert.ToString(Eval("Problem"))== "No Problem")?System.Drawing.Color.Green : System.Drawing.Color.Red %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Cash Limit">
                            <ItemTemplate>
                                <asp:Label ID="Lblcustomerclaimtypeid" runat="server" Text='<%# Bind("CashLimit") %>'
                                    ForeColor='<%#(Convert.ToString(Eval("Problem"))== "No Problem")?System.Drawing.Color.Green : System.Drawing.Color.Red %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <RowStyle BackColor="#EEEEEE" Font-Size="Small" ForeColor="Black" />
                    <EmptyDataRowStyle Font-Size="Small" />
                    <FooterStyle BackColor="#CCCCCC" ForeColor="Black" />
                    <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
                    <SelectedRowStyle BackColor="#3B5686" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle BackColor="#5F72A1" Font-Bold="True" ForeColor="White" />
                    <AlternatingRowStyle BackColor="#DCDCDC" />
                </asp:GridView>
                <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
                    <ProgressTemplate>
                        <table width="100%">
                            <tr>
                                <td align="center">
                                    <img src="/../../Images/loader.gif" alt="Please Wait..." />
                                </td>
                            </tr>
                        </table>
                    </ProgressTemplate>
                </asp:UpdateProgress>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table width="100%">
            <tr style="margin-top: 20px;">
                <td align="center">
                    <asp:Button ID="BtnSubmit" runat="server" Text="Submit" Height="27px" Width="81px"
                        Enabled="false" Visible="false" OnClick="BtnSubmit_Click" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
