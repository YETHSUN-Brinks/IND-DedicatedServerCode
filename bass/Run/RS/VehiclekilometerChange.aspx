<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="VehiclekilometerChange.aspx.vb" Inherits="Run_RS_VehiclekilometerChange" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
   
    <script type="text/javascript">
   <!--
    function Showalert() {
        String;
    }
   //-->
</script>
<style type="text/css">
        .modalBackground
        {
            background-color: Gray;
            filter: alpha(opacity=80);
            opacity: 0.8;
            z-index: 10000;
        }
        
        #div_Popup
        {
            display: none;
            position: fixed;
            top: 10%;
            left: 45%;
            height: 200px;
            width: 500px;
            background-color: White;
            border: 2px solid black;
        }
    </style>
    <style type="text/css">
    .normalTextSmaller
{
    FONT-WEIGHT: normal;
    FONT-SIZE: 9pt;
    COLOR: #000000;
    FONT-FAMILY: Verdana,Tahoma,Arial, 'Times New Roman';
    TEXT-DECORATION: none;
}
        </style>
<td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td valign="top" class ="smlheading">Run Date&nbsp; 
                            <asp:TextBox ID="rundate" runat="server" CssClass="fr2"> </asp:TextBox>

                       </td>                     
                                                
                            <td valign="top" class ="smlheading"> Branch &nbsp; 
                            <asp:DropDownList ID="ddlbranch" Width="140px" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid" validationgroup ="VV" AppendDataBoundItems="True" AutoPostBack="True">
                            </asp:DropDownList>
                        </td>
                      <td>
                        <asp:RequiredFieldValidator ForeColor="Red" ID="ReqValidateEmpCode" runat="server"
                        InitialValue="0" ErrorMessage="Please select Branch" Display="Dynamic"
                        ValidationGroup ="VV" ControlToValidate="ddlbranch"> </asp:RequiredFieldValidator>
                    </td>                        
                       <td valign ="top" class ="smlheading"> Route No&nbsp; 
                      <asp:DropDownList ID="ddlroute" Width="140px" runat="server" DataTextField="routeno" DataValueField="routeid"
                      CssClass="fr2" AutoPostBack="True">
                     </asp:DropDownList>                       
                       </td>
                        <td>
                        <asp:RequiredFieldValidator ForeColor="Red" ID="RequiredFieldValidator1" runat="server"
                        InitialValue="0" ErrorMessage="Please select Route No" Display="Dynamic"
                       validationgroup ="VV" ControlToValidate="ddlroute"> </asp:RequiredFieldValidator>
                    </td>           
                    

                        <td>
                        <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../../images/search1.gif"
                                AlternateText="Search" ValidationGroup ="SV"  AccessKey="s"></asp:ImageButton>
                         <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                            
                        </td> 
                    </tr>
                    <tr>
                       <td valign="top">
                            
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="rundate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None"> </asp:RegularExpressionValidator>
                            <ajax:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="rundate"
                        Format="dd/MM/yyyy" PopupButtonID="TextBox1" DaysModeTitleFormat="dd/MM/yyyy">
                    </ajax:CalendarExtender>
                        </td>        
                        
                    </tr>
                </table>
            </td>      
           


            <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
             <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
             </tr>
            </table>
             <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
             <tr valign="top">
             <td valign="top">
                 <asp:Label ID="Label1" runat="server" Text="Start Km"  
                     Width="90px" CssClass="smlHeading"></asp:Label>
                 <%-- <asp:Label ID="Lblbranchname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                                <asp:Label ID="hdnbranchname" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.branchname") %>'
                                    Visible="False" />--%><%-- <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>--%>&nbsp;<asp:TextBox ID="txtkmin" runat="server" width="120px"></asp:TextBox> 
                 <%--<asp:Label ID="lblatmnumber" runat="server" Text='<%# DataBinder.Eval(Container, "atmnumber") %>'
                                    Visible="False" /> --%><%-- <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>--%>&nbsp;<asp:Label 
                     ID="Label11" runat="server" Text="Start Date"  
                     Width="75px" CssClass="smlHeading"></asp:Label>
             &nbsp;<asp:TextBox ID="txtStartTime" runat="server" width="120px"></asp:TextBox> 
            &nbsp;<asp:Label ID="Label13" runat="server" Text="Start Time"  
                     Width="75px" CssClass="smlHeading"></asp:Label>
                 <asp:TextBox ID="txtStartTime1" runat="server" width="50px"></asp:TextBox> 
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:Label ID="Label4" runat="server" Text="Vehicle" CssClass="smlHeading" 
                     Width="70px"></asp:Label>
                       <asp:DropDownList ID="ddlvehiclebranch" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="vehicleno" 
                     DataValueField="vehicleid">
                            </asp:DropDownList>
              &nbsp;</td>                                     
             </tr>
                       

             <tr>
             <td>
                 <%--<asp:Label ID="lblatmnumber" runat="server" Text='<%# DataBinder.Eval(Container, "atmnumber") %>'
                                    Visible="False" /> --%>
            <asp:Label ID="Label3" runat="server" Text="End Km" CssClass="smlHeading" 
                     Width="90px"></asp:Label>
              &nbsp;<asp:TextBox ID="txtkmout" runat="server"  Width="120px"></asp:TextBox>
                 <%-- <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>--%><%--<asp:Label ID="lblatmnumber" runat="server" Text='<%# DataBinder.Eval(Container, "atmnumber") %>'
                                    Visible="False" /> --%>&nbsp;<asp:Label ID="Label12" 
                     runat="server" Text="End Date" CssClass="smlHeading" 
                     Width="70px"></asp:Label>
              &nbsp; <asp:TextBox ID="txtEndTime" runat="server"  Width="120px"></asp:TextBox>
                 &nbsp;<asp:Label ID="Label14" 
                     runat="server" Text="End Time" CssClass="smlHeading" 
                     Width="75px"></asp:Label>
                 <asp:TextBox ID="txtEndTime1" runat="server"  Width="50px"></asp:TextBox>
                 </td>
             </tr>
             <tr>
             <td>
             
                 <asp:Label ID="Label2" runat="server" Text="Atm Officer 1" CssClass="smlHeading"
                     Width="90px"></asp:Label>
             &nbsp;<asp:DropDownList ID="ddlatmo1branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlatmo1branch_OnSelectedIndexChanged"
                                                        DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="DDatmoff1" 
                     runat="server"  Width ="180px" DataTextField="fname"
                                                        DataValueField="employeeid" 
                     AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    &nbsp;<asp:Label ID="Label6" runat="server" 
                     Text="Gunman 1" CssClass="smlHeading"
                     Width="75px"></asp:Label>
                     <asp:DropDownList ID="ddlgunman1branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlgunman1branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlgunman1" 
                     runat="server" Width ="180px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
             
             </td>
             </tr>
             <tr>
             <td>
             
                 <asp:Label ID="Label5" runat="server" Text="Atm Officer 2" 
                     CssClass="smlHeading" Width="90px"></asp:Label>
                 &nbsp;<asp:DropDownList ID="ddlatmo2branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlatmo2branch_OnSelectedIndexChanged"
                                                        DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="DDatmoff2" 
                     runat="server"  Width ="180px" DataTextField="fname"
                                                        DataValueField="employeeid" 
                     AutoPostBack="false">
                                                    </asp:DropDownList>
                                                    &nbsp;<asp:Label ID="Label7" runat="server" 
                     Text="Gunman 2" CssClass="smlHeading"
                     Width="75px"></asp:Label>

                      <asp:DropDownList ID="ddlgunman2branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlgunman2branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlgunman2" 
                     runat="server" Width ="180px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
             
             </td>
             </tr>
             <tr>
             <td>
                 <%-- <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>--%><asp:Label ID="Label8" runat="server" Text="Loader 1" CssClass="smlHeading"
                     Width="90px"></asp:Label>
                     &nbsp;<asp:DropDownList ID="ddlloader1branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlloader1branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlloader1" 
                     runat="server" Width ="180px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
             &nbsp;<asp:Label ID="Label9" runat="server" Text="Driver" CssClass="smlHeading" 
                     Width="75px"></asp:Label>
                 <asp:DropDownList ID="ddldriverbranch" AutoPostBack="true" Width="150px" 
                     runat="server" OnSelectedIndexChanged ="ddldriverbranch_OnSelectedIndexChanged"
                                                        CssClass="fr2" 
                     DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddldriver" 
                     runat="server" Width ="180px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
             </td>
             </tr>
             <tr>
             <td>

                 <asp:Label ID="Label10" runat="server" Text="Loader 2" CssClass="smlHeading"
                     Width="90px"></asp:Label>
  &nbsp;<asp:DropDownList ID="ddlloader2branch" AutoPostBack="true" Width="150px" runat="server" OnSelectedIndexChanged ="ddlloader2branch_OnSelectedIndexChanged"
                                                        CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                                                    </asp:DropDownList>
                                                    <asp:DropDownList ID="ddlloader2" 
                     runat="server" Width ="180px" CssClass="fr2" DataTextField="fname"
                                                        DataValueField="employeeid">
                                                    </asp:DropDownList>
             </td>
             </tr>
             <tr>
              <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                  <%--<asp:Label ID="lblatmnumber" runat="server" Text='<%# DataBinder.Eval(Container, "atmnumber") %>'
                                    Visible="False" /> --%>
                                    <br />
            </td>

            </tr>
                 <tr>
            <td align="left" height="300" valign="top" colspan="3" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="dgkilomter" runat="server" Width="100%"
                    HeaderStyle-BackColor="#eeeeee" EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False"                    
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"                  
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="False" >
                   <%-- <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>--%>
                     <HeaderStyle Font-Bold="True" CssClass="grid-header" 
                        BackColor="#EEEEEE" Font-Strikeout="False"></HeaderStyle>
                     <PagerStyle CssClass="smlheading"></PagerStyle>                    
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>                        
                    <Columns>
                       
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="10.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                
                                     <asp:Label ID="lblAtm" CssClass="normalTextSmaller" Text='ATM' runat="server" ForeColor="Black" />                               
                            </HeaderTemplate>
                            <ItemTemplate>
                                <%--<asp:Label ID="lblatmnumber" runat="server" Text='<%# DataBinder.Eval(Container, "atmnumber") %>'
                                    Visible="False" /> --%>

                                    <asp:Label ID="Lblatmnumber1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                    runat="server" />
                                <asp:Label ID="Lblatmnumber" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.atmnumber") %>'
                                    Visible="False" />
                                   
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="23.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="lblCusAtm" CssClass="normalTextSmaller" Text='Customer Atm' runat="server" />  
                               
                            </HeaderTemplate>
                            <ItemTemplate>
                                 <%--<asp:Label ID="lblcustname" runat="server" Text='<%# DataBinder.Eval(Container, "customername") %>'
                                    Visible="False" /> --%>
                                    <asp:Label ID="lblcusname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                    runat="server" />
                                <asp:Label ID="lblcusname1" runat="server" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.customername") %>'
                                    Visible="False" />

                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="13.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="13.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:Label ID="lblBillingCus" CssClass="normalTextSmaller" Text='Billing Customer' runat="server" />  
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                               <%-- <asp:Label ID="lblbilltocus" runat="server" Text='<%# DataBinder.Eval(Container, "billtocustomer") %>'
                                    Visible="False" /> --%>
                                    <asp:Label ID="lblbilltocus" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                    runat="server" />
                                <asp:Label ID="lblbilltocus1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.billtocustomer") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="23.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                               <asp:Label ID="lblServiceCus" CssClass="normalTextSmaller" Text='Service Customer' runat="server" />  
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                           <%-- <asp:Label ID="lblbillservice" runat="server" Text='<%# DataBinder.Eval(Container, "customername") %>'
                                    Visible="False" /> --%>
                            <asp:Label ID="Lblcustname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                    runat="server" />
                                <asp:Label ID="Lblcustname1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.customername") %>'
                                    Visible="False" />
                              
                            </ItemTemplate>
                        </asp:TemplateColumn>

                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="23.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="23.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                               <asp:Label ID="lblServiceType" CssClass="normalTextSmaller" Text='Service Type' runat="server" />  
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                           <%-- <asp:Label ID="lblbillservice" runat="server" Text='<%# DataBinder.Eval(Container, "customername") %>'
                                    Visible="False" /> --%>
                            <asp:Label ID="Lblsertype" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetype")%>'
                                    runat="server" />
                                <asp:Label ID="Lblsertype1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.servicetype") %>'
                                    Visible="False" />
                              
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="4.5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="4.5%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                               <asp:Label ID="lblKilometer" CssClass="normalTextSmaller" Text='Kilometer' runat="server" />  
                               
                            </HeaderTemplate>
                            <ItemTemplate>
                            <asp:Textbox ID="txtkilomiter" CssClass="normalTextSmaller" Height ="25px" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "km")%>'
                                    runat="server" TextMode="Number" Width="70px" />
                                <asp:Textbox ID="txtkilomiter1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.km") %>'
                                    Visible="False"  Width="70px"/>                                                  
                                                              
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                 <asp:Label ID="lblArrivalDate" CssClass="normalTextSmaller" Text='Arrival Date' runat="server" />  
                               
                            </HeaderTemplate>
                            <ItemTemplate>
                             <asp:Textbox ID="txtarrivalDate" CssClass="normalTextSmaller" Height ="25px" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "arrivaldate")%>'
                                    runat="server" width="90px"/>
                                <asp:Textbox ID="txtarrivalDate1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.arrivaldate") %>'
                                    Visible="False" Width="90px"  />  
                                     
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="8%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="8%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                 <asp:Label ID="lblArrival" CssClass="normalTextSmaller" Text='Arrival Time' runat="server" />  
                               
                            </HeaderTemplate>
                            <ItemTemplate>
                             <asp:Textbox ID="txtarrivaltime" CssClass="normalTextSmaller" Height ="25px" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "arrivaltime")%>'
                                    runat="server" width="70px"/>
                                <asp:Textbox ID="txtarrivaltime1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.arrivaltime") %>'
                                    Visible="False" Width="70px"  />  
                                     <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ValidationGroup="A"
                                            ForeColor="Red" Display="Dynamic" ErrorMessage="Enter Proper Time" ControlToValidate="txtarrivaltime"
                                            ValidationExpression="([01]?[0-9]|2[0-3]):[0-5][0-9]"></asp:RegularExpressionValidator>       
                             <%-- <asp:Label ID="txtarrivaltime" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "arrivaltime")%>'
                                    runat="server" />
                                <asp:Label ID="txtarrivaltime1" runat="server"  Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.arrivaltime") %>'
                                    Visible="False" />--%>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                               <asp:Label ID="lblKm" CssClass="normalTextSmaller" Text='Dept Date' runat="server" />  
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                            <asp:Textbox ID="txtdeptDate" CssClass="normalTextSmaller" Height ="25px" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "departuredate")%>'
                                    runat="server" Width="90px" />
                                <asp:Textbox ID="txtdeptDate1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.departuredate") %>'
                                    Visible="False" Width="90px" />  
                                    
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                               <asp:Label ID="lblKm" CssClass="normalTextSmaller" Text='Dept time' runat="server" />  
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                            <asp:Textbox ID="txtdepttime" CssClass="normalTextSmaller" Height ="25px" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "departuretime")%>'
                                    runat="server" Width="70px" />
                                <asp:Textbox ID="txtdepttime1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.departuretime") %>'
                                    Visible="False" Width="70px" />  
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ValidationGroup="A"
                                            ForeColor="Red" Display="Dynamic" ErrorMessage="Enter Proper Time" ControlToValidate="txtdepttime"
                                            ValidationExpression="([01]?[0-9]|2[0-3]):[0-5][0-9]"></asp:RegularExpressionValidator>        
                               <%--<asp:Label ID="txtdepttime" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "departuretime")%>'
                                    runat="server" />
                                <asp:Label ID="txtdepttime1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.departuretime") %>'
                                    Visible="False" />--%>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="10.6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="10.6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                
                                     <asp:Label ID="lbl1" CssClass="normalTextSmaller" Text='Entry From' runat="server" ForeColor="Black" />                               
                            </HeaderTemplate>
                            <ItemTemplate>
                             
                                   <asp:Label ID="lblEntryFrom" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "EntryFrom")%>'
                                    runat="server" />
                                <asp:Label ID="lbl13" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.EntryFrom") %>'
                                    Visible="False" />
                                  
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn Visible ="false">                       
                            <HeaderTemplate>
                               <asp:Label ID="HFlag" CssClass="normalTextSmaller" Visible ="false" Text='Dept time' runat="server" />  
                                
                            </HeaderTemplate>                           
                            <ItemTemplate>
                             
                                <asp:Label ID="lblflag" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.Flag") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>

                          <asp:TemplateColumn Visible ="false">                       
                                     
                              <HeaderTemplate>
                               <asp:Label ID="Hatmid" CssClass="normalTextSmaller" Visible ="false" Text='DAtmid' runat="server" />  
                                
                            </HeaderTemplate>                           
                            <ItemTemplate>                             
                                <asp:Label ID="lbldailyrunatmid" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid") %>'
                                    Visible="False" />
                                    <asp:Label ID="lbldailyrunatmid1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>

                        <asp:TemplateColumn Visible ="false">                     
                              
                               <HeaderTemplate>
                               <asp:Label ID="Hstopid" CssClass="normalTextSmaller" Visible ="false" Text='Stopid' runat="server" />  
                                
                            </HeaderTemplate>    
                                                       
                            <ItemTemplate>                             
                                <asp:Label ID="lbldailyrunstopid" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid") %>'
                                    Visible="False" />
                                    <asp:Label ID="lbldailyrunstopid1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid") %>'
                                    Visible="False" />
                            </ItemTemplate>
                        </asp:TemplateColumn>  
                        
                          <asp:TemplateColumn Visible ="false">   
                         
                           <HeaderTemplate>
                               <asp:Label ID="HDailyId" CssClass="normalTextSmaller" Visible ="false" Text='Stopid' runat="server" />  
                                
                            </HeaderTemplate>    
                                                       
                            <ItemTemplate>                             
                                <asp:Label ID="lbldailyid" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.dailyrunid") %>'
                                    Visible="False" />
                                    <asp:Label ID="lbldailyid1" runat="server" Text='&nbsp;<%# DataBinder.Eval(Container, "DataItem.dailyrunid") %>'
                                    Visible="False" />
                            </ItemTemplate> 
                        
                          </asp:TemplateColumn>              

                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="12%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>                           
                           
                        </asp:TemplateColumn>

                        
                     
                    </Columns>
                </asp:DataGrid>
                
                      </td>
                 </tr>
                 
             </TABLE>             
              <table>
               <tr>
                       <td class="normalTextSmaller" align="left" colspan="2">
                          <asp:Label ID="lblShwMsg" runat="server" EnableViewState="False" 
                               Font-Size="Medium" ForeColor="Red"></asp:Label></td>
                       </tr>
                       <tr>
                       <td class="normalTextSmaller" align="center" colspan="2">
                          <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
                       </tr>
                </table>
             <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="25%">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="lbsubmit" accesskey="s" type="submit" validationgroup ="VV" value="Submit" name="lbsubmit" runat="server">
                        </td>                       
                        <td valign="top" align="left" width="10%">
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../../default.aspx')"
                                value="Cancel" runat="server">
                        </td>
                        <td width="40%">
                       <input id="btnBack" type="button" onclick="function1()"
                                value="Back" runat="server">
                        </td>
                    </tr>
                </table>
             
  
 <script type="text/javascript">
     function function1() {
         //window.history.back(+2);
         window.history.go(-2);

     }
   </script>

  
</asp:Content>

