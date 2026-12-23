<%@ Page Language="VB" AutoEventWireup="false" CodeFile="CDMDetailsnew.aspx.vb" Inherits="REPORTS_BNAReport_CDMDetailsnew" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="<%=Application("APPLICATION_PATH")%>/css/styles.css" type="text/css"
        rel="stylesheet">
         <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.6/jquery.min.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js" type="text/javascript"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="Stylesheet" type="text/css" />
 
    <script type="text/javascript">
        $(function () {
            $("[id$=txtfromdate]").datepicker({
                dateFormat: 'yy-mm-dd'

                //                showOn: 'button',
                //                buttonImageOnly: true,
                //                buttonImage: 'http://jqueryui.com/demos/datepicker/images/calendar.gif'
            });
            $("[id$=txttodate]").datepicker({
                dateFormat: 'yy-mm-dd'


            });
        });
    </script>
    <style type="text/css">
        .style1
        {
            width: 147px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
   <ajaxToolkit:ToolkitScriptManager ID="toolkitScriptManager1" runat="server">
    </ajaxToolkit:ToolkitScriptManager>
      <table width="100%">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <asp:Label runat="server" ID="lblheader"></asp:Label>
                </td>
            </tr>
            <%--   <tr>
                <td bgcolor="#0066cc" colspan="2" height="1">
                    <img height="1" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0">
                </td>
            </tr>--%>
            <tr>
                <td valign="top" width="100%" bgcolor="#8caee1" colspan="2" height="1">
                    <table cellspacing="0" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td valign="middle">
                                <font face="arial" size="2">
                                    <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
                                        href="../../default.aspx" title="Home">Home</a></font>&nbsp;
                                    <%-- <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP--%>
                                    <img alt="" hspace="0" src="../../images/arrow1.gif" border="0">&nbsp;CDM Details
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
    <table cellspacing="2" cellpadding="0" border="0" width="100%">
    <table cellspacing="2" cellpadding="0" border="0" width="100%">
        <tr>
            
            <td align="center" class="smlheading">
                <asp:Label ID="Label1" runat="server" Text="From DateTime :"></asp:Label> 
            </td>
            
            <td Width="282px" >
                <asp:TextBox ID="txtfromdate" runat="server" Width="80px"></asp:TextBox>
                <asp:TextBox ID="txtfromtime" runat="server" Width="80px">00:00:00</asp:TextBox>
            </td>
            <td align="center" class="smlheading">
                <asp:Label ID="Label2" runat="server" Text="To DateTime :"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txttodate" runat="server" Width="80px"></asp:TextBox>
                <asp:TextBox ID="txttotime" runat="server" Width="80px">23:59:59</asp:TextBox>
            </td>
            <td align="center" class="smlheading" >
                <asp:Label ID="Label3" runat="server" Text="Safe :"></asp:Label>
            </td>
            <td >
                <asp:TextBox ID="txtsafe" runat="server" Width="149px"></asp:TextBox>
            </td>
            <td  align="center" class="smlheading">
                <asp:Label ID="Label4" runat="server" Text="TransId :"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txtactivityby" runat="server" Width="149px"></asp:TextBox>
            </td>
            
        </tr>
         <tr>
         
            <td align="center" class="smlheading">
               
            </td>
            
            <td class="style1" >
              
            </td>
            <td align="center" class="smlheading">
               
            </td>
            <td>
              
            </td>
            <td align="center" class="smlheading" >
               
            </td>
            <td >
             
            </td>
            <td  align="center" class="smlheading">
               
            </td>
            <td>
              
            </td>
         </tr>
        <tr>
            <td  align="center" class="smlheading">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="Label5" runat="server" Text="Branch :"></asp:Label>
            </td>
            <td align="left">
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" Width="160px"  />
                <asp:Label ID="Labelbr" runat="server" ForeColor="Red"></asp:Label>
            </td>
             <td  align="center" class="smlheading">
                <asp:Label ID="Label6" runat="server" Text="Deposited By :"></asp:Label>
            </td>
            <td align="left" class="smlheading">
               <asp:TextBox ID="txtdepositedby" runat="server" Width="160px"></asp:TextBox>
            </td>
            <td >
                
            </td>
             <td >
               <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" />
            </td>
        </tr>
    </table>
    <br />
        <%--<tr>
            <td align="center" class="smlheading" valign="top" width="100%">
                Safe :
                <asp:TextBox ID="txtsafe" runat="server" Width="149px"></asp:TextBox>
                &nbsp;&nbsp;
                <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />
            </td>
        </tr>--%>
        <tr>
            <td valign="top" align="left" width="100%">
            </td>
        </tr>
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
           <%-- <tr>
                <td align="center" valign="middle" bgcolor="#ffffff">
                   
                    <asp:Label ID="lblTitleParentGriddayendprocess" Style="margin-left: 20px; font-weight: bold"
                        runat="server" Text="Summary" ForeColor="Black"></asp:Label>
                </td>
            </tr>--%>
            <tr>
                <td height="1" bgcolor="#000000" valign="top">
                    <%-- <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
                </td>
            </tr>
            <tr>
                
<%--              <td height="300" width="80%" valign="top" bgcolor="#ffffff"  style="overflow: scroll">                    
                </td>--%>
                <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:GridView ID="customerBreakupGrid" runat="server" AutoGenerateColumns="False"
                    HeaderStyle-BackColor="#eeeeee" ShowHeaderWhenEmpty="true" BorderColor="#CCCCCC"
                    BorderStyle="None" BorderWidth="0px" CellPadding="4" AllowPaging="True" PageSize="15"
                    Width="100%" EmptyDataText="No Record Found." >
                    <RowStyle ForeColor="#000066" />
                    <FooterStyle BackColor="White" ForeColor="#000066" />
                    <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
                    <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" Font-Underline="false" ForeColor="Black">
                    </HeaderStyle>
                    <EmptyDataRowStyle ForeColor="Red" />
                    <Columns>
                       <asp:TemplateField HeaderText="Impound Notes" SortExpression="ImpoundDenom" >
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Font-Underline="true"></ItemStyle>
                            <ItemTemplate>                                
                                <asp:HyperLink runat="server" ID="hlpendpk" Text='<%# Eval("ImpoundDenom") %>' ForeColor="#0066FF" 
                                NavigateUrl=<%#"javascript:_popupWin=window.open('SafeDetails.aspx?safeno=" + Eval("safeno") + "&Billtocustomer=" + Eval("Billtocustomer") + "&TransId=" + Eval("transid") + "&userid=" + Eval("employeename") + "&DepositDate=" + Eval("depositedate") + "&Servicecustomer=" + Eval("customername") + "&Department=" + Eval("Department") + "','_popupWin','left=30,top=200,width=1100,height=500,resizable=yes,scrollbars=yes');_popupWin.focus()"%>>                                     
                                </asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Safe No ">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>                                
                                <%--<asp:HyperLink runat="server" ID="hlpendpk" Text='<%# Eval("safeno") %>'> </asp:HyperLink>--%>
                                <asp:Label ID="hlpendpk" runat="server" Text='<%# Eval("safeno") %>'></asp:Label>                                    
                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Bill Customer" SortExpression="Billtocustomer">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="Billtocustomer" runat="server" Text='<%# Eval("Billtocustomer") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Service Customer" SortExpression="customername">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="Servicecustomer" runat="server" Text='<%# Eval("customername") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Department" SortExpression="Department" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="Department" runat="server" Text='<%# Eval("Department") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="User ID">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="employeename" runat="server" Text='<%# Eval("employeename") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount" SortExpression="Amount">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="DepAmount" runat="server" Text='<%# Eval("Amount","{0:n}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="2000" SortExpression="2000">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl2000" runat="server" Text='<%# Eval("denom2000") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="500" SortExpression="500">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl500" runat="server" Text='<%# Eval("denom500") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="200" SortExpression="200">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl200" runat="server" Text='<%# Eval("denom200") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                          <asp:TemplateField HeaderText="100" SortExpression="100">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl200" runat="server" Text='<%# Eval("denom100") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                         
                         <asp:TemplateField HeaderText="50" SortExpression="50">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl50" runat="server" Text='<%# Eval("denom50") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="20" SortExpression="20">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl20" runat="server" Text='<%# Eval("denom20") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="10" SortExpression="10">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbl10" runat="server" Text='<%# Eval("denom10") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       <asp:TemplateField HeaderText="DepositeDate" SortExpression="depositedate">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="depositedate" runat="server" Text='<%# Eval("depositedate") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>                       
                        <asp:TemplateField HeaderText="Deposite Type" SortExpression="Deposite_Type">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="Deposite_Type" runat="server" Text='<%# Eval("Deposite_Type") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Transid" SortExpression="transid">
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="transid" runat="server" Text='<%# Eval("transid") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                       
                    </Columns>
                </asp:GridView>
            </td>
            </tr>
           
        </table>
    </table>
        
    </form>
</body>
</html>
