<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddingChekInformation.aspx.cs"
    Inherits="AddingChekInformation" ViewStateEncryptionMode="Never" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics4.Web.v13.1, Version=13.1.20131.2188, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register TagPrefix="My" TagName="chequeUsercontrol" Src="~/UserControls/CheckDataEntry.ascx" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            height: 26px;
        }        
        tbody.pointer > tr > td
        {
            cursor: hand;
        }
        .buttonsty
        {
            min-width: 6em;
            padding: 7px 10px;
            border: 1px solid rgb(171, 171, 171);
            background-color: rgb(253, 253, 253);
            margin-left: 10px;
            font-family: "Segoe UI" , "Segoe" ,Tahoma,Helvetica,Arial,sans-serif;
            font-size: 11px;
            color: rgb(68, 68, 68);
        }
        .style3
        {
            height: 40px;
        }
         .modalBackground
    {

        background-color: rgb(253, 253, 253);

        filter: alpha(opacity=90);

        opacity: 0.8;

    }

    .modalPopup
    {

        background-color: #FFFFFF;

        border-width: 3px;

        border-style: solid;

        border-color: black;

        padding-top: 5px;

        padding-left: 10px;

        width: 400px;

        height: 220px;

    }
    
     .hiddencol
  {
    display: none;
    
  }
  
   .Caption123
{
	font-size: 12px;
	padding:5px 0px 5px 8px;
	overflow: hidden;
	text-align:left;
	height: 25px;
	font-weight:normal;
	border-top:1px solid #777777;
    border-right:1px solid #777777;
    border-bottom:1px solid #777777;
    border-left:1px solid #888888;
    color: #FFFFFF; 
    background-color:#777777;
}
 #dgvatms tr.rowHover:hover

        {

            background-color: rgb(204, 204, 204);
            font-family: Arial;

        }
      .grid .datatable .selectedItem-row TD {
        border-bottom: #bbd9ee 1px solid;
        text-align: left;
        padding-bottom: 6px;
        padding-left: 4px;
        padding-right: 4px;
        font-size: 0.7em;
        border-top: #bbd9ee 1px solid;
        padding-top: 6px;
        background-color: #d7ffcd;
    }

    .underline
    {
        text-decoration: none;

    }

    </style>
    <script type="text/javascript">
        function conformation(){

            if (confirm('Are you sure you want to Delete this record?') == true) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
</head>
<body style="margin: 0px">
    <form id="form1" runat="server">
    <ig:WebScriptManager ID="WebScriptManager1" runat="server">
    </ig:WebScriptManager>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1"
        DynamicLayout="true">
        <ProgressTemplate>
            <div style="position: fixed; left: 40%; top: 40%;">
                <asp:Image ID="LoaderImage" runat="server" ImageUrl="~/Images/ajax-loader.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%"   cellpadding="0px" style="margin: 0px;height:50px" cellspacing="0px">
                <tr  style="background-color:rgb(246, 246, 246);"  >
                <%--style="background: url('Images/top.jpg') repeat"--%>
                    <td style="width: 30%;border-bottom:1px solid #dcdcdc" valign="middle" ;>
                        <img src="Images/logo.gif" alt="Brinks" />
                    </td>
                    <td align="center"  valign="middle" style="padding-right: 100px;border-bottom:1px solid #dcdcdc">
                        <h3 style="color: Black;margin:0px;padding:0px;">
                            Cheque Management System Version 1.0.0
                        </h3>
                    </td>
                    <td  style="border-bottom:1px solid #dcdcdc;width:20%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tr>
                                                   
                                                      <td>
                                                        <a href="../BASS/default.aspx" title="Home" style="text-decoration:none;color:Black"  runat="server" id="atcontact">Home</a></td>
                                                       <td>
                                                        <a href="../BASS/logout.aspx" title="Sign out" style="text-decoration:none;color:Black" runat="server" id="atso">Sign Out</a></td>
                                                    <td class="li">
                                                        <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                        </b>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                 
                </tr>
            </table>
            <table style="width: 97%;" align="center">
                <tr>
                    <td width="10%" valign="top">
                        <asp:Label ID="RunDate" Text="Run Date :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 13%">
                        <asp:Label ID="LblBranch" Text="Branch :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 13%">
                        <asp:Label ID="LblBillCustomer" Text="Bill Customer :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 13%">
                        <asp:Label ID="LblCustomer" Text="Customer :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 7%">
                        <asp:Label ID="lblroutetype" Text="RouteType :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 7%">
                        <asp:Label ID="LblRouteNo" Text="Route No :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 7%">
                        <asp:Label ID="LblType" Text="Status :" runat="server"></asp:Label>
                    </td>
                    <td class="smlheading" valign="top" style="width: 7%">
                        <asp:Label ID="LblAtmNumber" Text="Atm No :" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td width="10%" class="smlheading" valign="top">
                        <ig:WebDatePicker ID="WDatePickerfromdate" Width="100%" runat="server" AutoPostBack="true"
                            AutoPostBackFlags-ValueChanged="On" DisplayModeFormat="dd/MM/yyyy"  HorizontalAlign="Left" 
                            OnValueChanged="WDatePickerfromdate_ValueChanged" OpenCalendarOnFocus="True">
                        </ig:WebDatePicker>
                    </td>
                    <td valign="top" align="left" style="width: 13%" class="style1">
                        <ig:WebDropDown ID="WDDbranch" runat="server" ValueField="branchid" TextField="branchname"
                            Width="100%" AutoSelectOnMatch="false" EnableAutoFiltering="Client" AutoPostBackFlags-SelectionChanged="On"
                            OnSelectionChanged="WDDbranch_SelectionChanged">
                        </ig:WebDropDown>
                    </td>
                    <td valign="top" align="left" style="width: 13%" class="style1">
                        <ig:WebDropDown ID="WDDbilltocust" ValueField="billtocustomerid" TextField="billtocustomer"
                            AutoSelectOnMatch="false" EnableAutoFiltering="Client" AutoPostBackFlags-SelectionChanged="On"
                            runat="server" Width="100%" OnSelectionChanged="WDDbilltocust_SelectionChanged">
                        </ig:WebDropDown>
                    </td>
                    <td valign="top" align="left" style="width: 13%" class="style1">
                        <ig:WebDropDown ID="WDDcustname" ValueField="customerid" TextField="customername"
                            EnableAutoFiltering="Client" AutoPostBackFlags-SelectionChanged="On" runat="server"
                            AutoSelectOnMatch="false" Width="100%" OnSelectionChanged="WDDcustname_SelectionChanged">
                        </ig:WebDropDown>
                    </td>
                    <td valign="top" align="left" style="width: 7%" class="style1">
                        <ig:WebDropDown ID="Wddroutetype" AutoPostBack="true" runat="server" Width="100%" AutoSelectOnMatch="false"
                            EnableAutoFiltering="Client" AutoPostBackFlags-SelectionChanged="On" 
                            onselectionchanged="Wddroutetype_SelectionChanged">
                            <Items>
                                <ig:DropDownItem Text="Route" Value="0">
                                </ig:DropDownItem>
                                <ig:DropDownItem Text="NotinRoute" Value="1">
                                </ig:DropDownItem>
                            </Items>
                        </ig:WebDropDown>
                        <%-- <asp:RadioButton runat="server" Text="Inroute" />
                        <asp:RadioButton ID="RadioButton1" runat="server" Text="NotInroute" />--%>
                    </td>
                    <td valign="top" align="left" style="width: 7%" class="style1">
                        <ig:WebDropDown ID="WDDrouteno" EnableAutoFiltering="Client" AutoSelectOnMatch="false"
                            runat="server" Width="100%" ValueField="routeid" TextField="routeno">
                        </ig:WebDropDown>
                    </td>
                    <td valign="top" align="left" style="width: 7%" class="style1">
                        <ig:WebDropDown ID="WDDtype"  runat="server" Width="100%">
                            <Items>
                                <ig:DropDownItem Text="" Value="0">
                                </ig:DropDownItem>
                                <ig:DropDownItem Text="Completed" Value="1">
                                </ig:DropDownItem>
                                <ig:DropDownItem Text="Pending" Value="2">
                                </ig:DropDownItem>
                            </Items>
                        </ig:WebDropDown>
                    </td>
                    <td valign="top" align="left" style="width: 7%" class="style1">
                        <asp:TextBox ID="txtatmnumber" runat="server" CssClass="fr2" Width="100%">	</asp:TextBox>
                    </td>
                    <td width="8%">
                        <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="~/Images/search1.gif"
                            AlternateText="Search" OnClick="ibsearch_Click"></asp:ImageButton>
                    </td>
                    <td>
                      <%--  <asp:Button Text="Home" CssClass="buttonsty" runat="server" ID="btnhome" OnClick="btnhome_Click" />--%>
                    </td>
                </tr>
            </table>
            <table  style="width: 97%;" align="center">
                <tr>
                    <td style="width: 20%;" valign="top">
                        <%--  &nbsp;&nbsp;<asp:Label runat="server" ID="lblatmcount" Font-Italic="true" Font-Bold="true"
                                Font-Size="Larger" Text="AtmsCount :" />--%>

                     <%--   <ig:WebDataGrid ID="wdgatm" runat="server" Height="400px" Width="100%" Visible="false"  AutoGenerateColumns="False"
                            OnItemCommand="wdgatm_ItemCommand" EnableDataViewState="True" ItemCssClass="pointer"
                            OnInitializeRow="wdgatm_InitializeRow">
                            <Columns>
                                <ig:TemplateDataField  Width="6px" Key="Add">
                                    <ItemTemplate>
                                        <asp:ImageButton runat="server" ID="ibadd" CommandName="Add" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'
                                            ImageUrl="~/Images/plus.gif" AlternateText="Add" Visible="false"></asp:ImageButton>--%>
                                        <%--<asp:ImageButton runat="server" ID="ibedit" CommandName="Add" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'
                                                ImageUrl="~/Images/icon-pencil.gif" AlternateText="Edit" Visible="false"></asp:ImageButton>
                                            <asp:ImageButton runat="server" ID="btnnillpickup"  Visible="false" ImageUrl="~/Images/checkmark.gif"
                                                CommandName="nillpickup" AlternateText="NoPickup" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'>
                                            </asp:ImageButton>
                                            <asp:ImageButton runat="server" ID="btnrevert" Visible="false" ImageUrl="~/Images/revert1.jpg"
                                                CommandName="revert" AlternateText="Revert" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'>
                                            </asp:ImageButton>--%>
                                   <%-- </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:TemplateDataField Width="6px" Key="edit"  >
                                    <ItemTemplate>
                                        <asp:ImageButton runat="server" ID="ibedit" CommandName="Add" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'
                                            ImageUrl="~/Images/icon-pencil.gif" AlternateText="Edit" Visible="false"></asp:ImageButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:TemplateDataField Width="7px" Key="nopickup" >
                                    <ItemTemplate>
                                        <asp:ImageButton runat="server" ID="btnnillpickup" Visible="false" ImageUrl="~/Images/checkmark.gif"
                                            CommandName="nillpickup" AlternateText="NoPickup" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'>
                                        </asp:ImageButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:TemplateDataField Width="7px" Key="revert" >
                                    <ItemTemplate>
                                        <asp:ImageButton runat="server" ID="btnrevert" Visible="false" ImageUrl="~/Images/revert1.jpg"
                                            CommandName="revert" AlternateText="Revert" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'>
                                        </asp:ImageButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:BoundDataField Header-Text="AtmNumber" Width="100px" DataFieldName="atmnumber"
                                    Key="atmnumber">
                                    <Header Text="AtmNumber" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Hidden="true"  Header-Text="Atm id" DataFieldName="atmid" Key="atmid">
                                    <Header Text="Atmid" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="Cheque Count" Width="100px" DataFieldName="CheckCount"
                                    Key="CheckCount">
                                    <Header Text="Cheque Count" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="Dropboxstatus" Hidden="true" Width="100px" DataFieldName="Dropboxstatus"
                                    Key="dropboxstatus">
                                    <Header Text="Dropboxstatus" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="billtocustomer" Width="100px" Hidden="true" DataFieldName="billtocustomer"
                                    Key="billtocustomer">
                                    <Header Text="billtocustomer" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="customername" Width="100px" Hidden="true" DataFieldName="customername"
                                    Key="customername">
                                    <Header Text="customername" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="routeid" Width="100px" Hidden="true" DataFieldName="routeid" Key="routeid">
                                    <Header Text="routeid" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="routeid" Width="100px" Hidden="true" DataFieldName="rundate" Key="rundate">
                                    <Header Text="routeid" />
                                </ig:BoundDataField>
                               
                            </Columns>
                            <Behaviors>
                                <ig:Filtering>
                                    <ColumnFilters>
                                        <ig:ColumnFilter ColumnKey="atmnumber">
                                            <ConditionWrapper>
                                                <ig:RuleTextNode />
                                            </ConditionWrapper>
                                        </ig:ColumnFilter>
                                    </ColumnFilters>
                                </ig:Filtering>
                                <ig:Selection RowSelectType="Single" CellClickAction="Row">
                                </ig:Selection>
                                <ig:Paging PageSize="15">
                                </ig:Paging>
                            </Behaviors>
                        </ig:WebDataGrid>--%>
                      <%--  <ig:WebDataGrid runat="server" Visible="false" EnableDataViewState="true" 
                            AutoGenerateColumns="false" ID="wdgatmsnew" Height="400px" Width="100%" 
                            oninitializerow="wdgatmsnew_InitializeRow" 
                            onitemcommand="wdgatmsnew_ItemCommand" >
                         <Columns>
                          <ig:TemplateDataField Key="asd">
                             <ItemTemplate>
                        
                             <asp:ImageButton ID="imgbtnadd" CommandName="Add" Visible="false" ImageUrl="~/Images/plus.gif" AlternateText="Add" runat="server" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'  />
                             <asp:ImageButton ID="imgbtnedit"  CommandName="Add" Visible="false" ImageUrl="~/Images/icon-pencil.gif" AlternateText="Edit" runat="server" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'  />
                             <asp:ImageButton ID="imgbtnnopickup"  CommandName="nillpickup" Visible="false" ImageUrl="~/Images/checkmark.gif" AlternateText="No Pickup"   runat="server" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'  />
                             <asp:ImageButton ID="imgbtnrevert"  CommandName="revert" Visible="false" ImageUrl="~/Images/revert1.jpg" AlternateText="Revet"  runat="server" CommandArgument='<%# DataBinder.Eval(((Infragistics.Web.UI.TemplateContainer)Container).Item, "Row.Index") %>'  />
                             </ItemTemplate>
                          </ig:TemplateDataField>
                                <ig:BoundDataField Header-Text="AtmNumber" Width="100px" DataFieldName="atmnumber"
                                    Key="atmnumber">
                                    <Header Text="AtmNumber" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Hidden="true"  Header-Text="Atm id" DataFieldName="atmid" Key="atmid">
                                    <Header Text="Atmid" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="Cheque Count" Width="100px" DataFieldName="CheckCount"
                                    Key="CheckCount">
                                    <Header Text="Cheque Count" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="Dropboxstatus" Hidden="true" Width="100px" DataFieldName="Dropboxstatus"
                                    Key="dropboxstatus">
                                    <Header Text="Dropboxstatus" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="billtocustomer" Width="100px" Hidden="true" DataFieldName="billtocustomer"
                                    Key="billtocustomer">
                                    <Header Text="billtocustomer" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="customername" Width="100px" Hidden="true" DataFieldName="customername"
                                    Key="customername">
                                    <Header Text="customername" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="routeid" Width="100px" Hidden="true" DataFieldName="routeid" Key="routeid">
                                    <Header Text="routeid" />
                                </ig:BoundDataField>
                                <ig:BoundDataField Header-Text="routeid" Width="100px" Hidden="true" DataFieldName="rundate" Key="rundate">
                                    <Header Text="routeid" />
                                </ig:BoundDataField>
                          

                         </Columns>
                        </ig:WebDataGrid>--%>


                        <div style="height:400px;width:100%;border: 1px solid #cccccc">
                        <asp:GridView runat="server" ID="dgvatms"   GridLines="Vertical" PageSize="15" 
                                AllowPaging="true" AllowSorting="true"  ShowHeaderWhenEmpty="true"   
                                RowStyle-CssClass="rowHover" AlternatingRowStyle-CssClass="rowHover" AutoGenerateColumns="false" 
                            Width="100%"  BorderColor="#CCCCCC" BorderStyle="Solid" ShowFooter="true" BorderWidth="1px"  
                            onrowcommand="dgvatms_RowCommand" onrowdatabound="dgvatms_RowDataBound" 
                                onpageindexchanging="dgvatms_PageIndexChanging" onsorting="dgvatms_Sorting" >
                            <HeaderStyle  BackColor="#777777" ForeColor="white"  Height="25px" Font-Underline="false"  HorizontalAlign="Center" VerticalAlign="Middle" Font-Size="15px" BorderColor="#CCCCCC" BorderStyle="Solid" BorderWidth="1px" />                           
                            <RowStyle Height="20px" Font-Size="13px" BorderColor="#CCCCCC" BorderStyle="Solid"  BorderWidth="1px" HorizontalAlign="Center" VerticalAlign="Middle" />
                            <AlternatingRowStyle BackColor="#F6F6F6"  HorizontalAlign="Center" VerticalAlign="Middle" />                            
                        <Columns>
                          
                        <asp:TemplateField>
                           <ItemTemplate>
                             <asp:ImageButton ID="imgbtnadd" runat="server" CommandArgument='<%# Container.DataItemIndex %>' CommandName="Add" Visible="false" ImageUrl="~/Images/plus.gif" AlternateText="Add" ToolTip="Add"     />
                             <asp:ImageButton ID="imgbtnedit" runat="server" CommandArgument='<%# Container.DataItemIndex %>'  CommandName="Add" Visible="false" ImageUrl="~/Images/icon-pencil.gif" AlternateText="Edit" ToolTip="Edit"     />
                             <asp:ImageButton ID="Imabtnnopickupedit" runat="server" CommandArgument='<%# Container.DataItemIndex %>' CommandName="nopickupedit" Visible="false" ImageUrl="~/Images/icon-pencil.gif" AlternateText="Revet" ToolTip="No pickup Edit"    />
                             <asp:ImageButton ID="imgbtnnopickup" runat="server" CommandArgument='<%# Container.DataItemIndex %>'  CommandName="nillpickup" Visible="false" ImageUrl="~/Images/checkmark.gif" AlternateText="No Pickup" ToolTip="No Pickup"    />
                             <asp:ImageButton ID="imgbtnrevert" runat="server" CommandArgument='<%# Container.DataItemIndex %>' CommandName="revert" Visible="false" ImageUrl="~/Images/revert1.jpg" AlternateText="Revet" ToolTip="Revet"    />
                             
                           </ItemTemplate>
                        </asp:TemplateField>
                            <asp:BoundField  HeaderText="Atm Number" DataField="atmnumber" SortExpression="atmnumber"   />
                            <asp:BoundField  HeaderText="atmid" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol"    DataField="atmid" />
                            <asp:BoundField  HeaderText="Cheque Count"  DataField="CheckCount" SortExpression="CheckCount"  />
                            <asp:BoundField  HeaderText="Dropboxstatus" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol"    DataField="Dropboxstatus" />
                            <asp:BoundField  HeaderText="billtocustomer" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol"   DataField="billtocustomer" />
                            <asp:BoundField  HeaderText="customername" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol"   DataField="customername" />
                            <asp:BoundField  HeaderText="routeid" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol"   DataField="routeid" />
                            <asp:BoundField  HeaderText="rundate" ItemStyle-CssClass="hiddencol" HeaderStyle-CssClass="hiddencol" FooterStyle-CssClass="hiddencol"   DataField="rundate" />                           

                           
                        </Columns>
                          <FooterStyle BackColor="#cccccc" Font-Bold="True" ForeColor="Black" BorderStyle="None" HorizontalAlign="Left" />
                        <%--   <SortedAscendingCellStyle BackColor="#FDF5AC" />
                           <SortedAscendingHeaderStyle BackColor="#4D0000" />
                          <SortedDescendingCellStyle BackColor="#FCF6C0" />
                          <SortedDescendingHeaderStyle BackColor="#820000" />--%>

                        </asp:GridView>
                        </div>
                    </td>
                    <td width="80%" valign="top">
                        <table width="100%">
                            <tr id="headerall" runat="server" visible="false">
                                <td colspan="5" bgcolor="rgb(204, 204, 204)">
                                    <table>
                                        <tr>
                                            
                                            <td class="style1">
                                                <asp:Label ID="Label3" runat="server" Font-Bold="true" Text="BilltoCustomer :"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblbilltocustomer" runat="server" Text="Billtocustomer"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="Label5" Font-Bold="true" runat="server" Text="Customer:"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblcust" runat="server" Text="Customer"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="Label2" runat="server" Font-Bold="true" Text="Atm No :"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblatmno" runat="server"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="Label7" Font-Bold="true" runat="server" Text="Route No:"></asp:Label>
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblrno" runat="server" Text="Routeno"></asp:Label>
                                                <asp:Label ID="lbldailyatmid" runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblrundate" runat="server" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr id="headerrow" visible="false" valign="top" runat="server">
                                <td class="tableHeaderText" align="left" bgcolor="rgb(246, 246, 246)" colspan="5">
                                    <asp:Label ID="Label9" Text="Please Enter Nill Cheque Information" runat="server" Font-Bold="true" Font-Size="Medium" ForeColor="Black"></asp:Label>
                                </td>
                            </tr>
                            <tr id="headerrow1" runat="server" valign="top" visible="false">
                                <td width="2%" align="right">
                                    <asp:Label runat="server" Text="Reason : "></asp:Label>
                                </td>
                                <td width="7%" align="left">
                                    <ig:WebDropDown ID="Wddreason" ValueField="rejectedreasonid" CssClass="" TextField="rejectedreason"
                                        AutoSelectOnMatch="false" EnableAutoFiltering="Client" AutoPostBackFlags-SelectionChanged="On"
                                        runat="server" Width="200px">
                                    </ig:WebDropDown>
                                </td>
                                <td width="3%" align="right">
                                    <asp:Label ID="Label1" runat="server" Text="Remarks : "></asp:Label>
                                </td>
                                <td width="7%" align="left">
                                    <asp:TextBox runat="server" ID="txtremarks" TextMode="MultiLine" MaxLength="500" Width="190px"></asp:TextBox>
                                </td>
                                <td width="10%">
                                    <asp:Button runat="server" Text="Save" ID="btnnillsave" OnClick="btnnillsave_Click" />
                                </td>
                            </tr>
                            <tr id="rowusercontrol" runat="server">
                                <td colspan="5">
                                    <My:chequeUsercontrol ID="chequeUsercontrol" Visible="false" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <!-- ModalPopupExtender -->
            <ajax:modalpopupextender id="mp1" runat="server" popupcontrolid="Panel1" TargetControlID="btn"  
                 backgroundcssclass="modalBackground" CancelControlID="btnClose" >

             </ajax:modalpopupextender>
             <asp:HiddenField runat="server" ID="btn" />
           <%--  <asp:Button ID="Button1" runat="server" Text="Close" />--%>
            <asp:Panel ID="Panel1" runat="server" align="center" Style="display: none; width: 400px; height:300px;" >
                   <table  style="border: Solid 2px #117fc0; width: 100%; "
                cellpadding="0" cellspacing="0">
                   <tr   style="background-color:rgb(204,204,204);height:1px">
                   <%--align="left" style="height: 10%; color: Black; font-weight: bold; padding: 3px; font-size: medium ;font-family: Calibri;"--%>
                    <td align="left" style="height:1px;">
                        <b>Alert</b>
                    </td>
             <%--       style="width: 25px;"--%>
                    <td style="height:1px" align="right" >
                       <asp:ImageButton ID="btnNo" runat="server" ImageUrl="~/Images/close.jpg"   Width="15px" />
                       </td>
                  </tr>
                  <tr>
                     <td colspan="2">
                   <asp:Label runat="Server" Text="Please Complete Cheque Pickup Entry For Bellow Dates"></asp:Label><br />
                   <asp:ListBox runat="server" Height="75%" ID="lbdates">

                      
                   </asp:ListBox><br />
                   </td>
                   </tr>
                   <tr>
                  <td colspan="2">
                     <asp:Button ID="btnClose" runat="server" Text="Close" />
                  </td>
                </tr>
                </table>
            </asp:Panel>
            
            <!-- ModalPopupExtender -->

            <!-- alertmessage -->

              <ajax:modalpopupextender id="mpalert" runat="server" popupcontrolid="Panel2" TargetControlID="HiddenField1"  
                 backgroundcssclass="modalBackground" CancelControlID="btnclosea" >

             </ajax:modalpopupextender>
             <asp:HiddenField runat="server" ID="HiddenField1" />       
            <asp:Panel ID="Panel2" runat="server" align="center" Style="display: none; width: 400px; height:300px;" >
                   <table  style="border: Solid 2px #117fc0; width: 100%; "
                cellpadding="0" cellspacing="0">
                   <tr   style="background-color:rgb(204,204,204);height:1px">                
                    <td align="left" style="height:1px;">
                        <b>Alert</b>
                    </td>            
                    <td style="height:1px" align="right" >
                       <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/Images/close.jpg"   Width="15px" />
                       </td>
                  </tr>
                  <tr>
                   <td colspan="2">
                   <asp:Label ID="lblmessage" Font-Italic="true" runat="Server" Text=""></asp:Label><br />              
                   </td>
                   </tr>
                   <tr>
                  <td colspan="2">
                     <asp:Button ID="btnclosea" runat="server" Text="Close" />
                  </td>
                </tr>
                </table>
            </asp:Panel>
               <!-- alertmessage -->






        </ContentTemplate>
    </asp:UpdatePanel>
    </form>
</body>
</html>
