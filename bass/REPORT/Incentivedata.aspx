<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Incentivedata.aspx.vb" Inherits="Report_Incentivedata" MaintainScrollPositionOnPostback="true" MasterPageFile="~/MPBASSMain.master" Title="Incentivedata Details" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
   <%-- <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <script language="javascript">

        function SelectAll(chkVal, idVal, conName) {

            var conlength = conName.length;
            var frm = document.forms[0];

            if (idVal.indexOf('conName') != -1 && chkVal == true)
                alert(5);
            for (i = 0; i < frm.length; i++) {
                if (idVal.indexOf(idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
                    if (chkVal == true) {
                        frm.elements[i].checked = true;
                    }
                    else {
                        frm.elements[i].checked = false;
                    }
                }
            }
        }


        function cancelme(pageurl) {

            window.location.href = pageurl;

        }

        function ValidationCheckadd() {
            var frm = document.forms[0];
            var vCount = 0;
            var vC = 0;
            for (i = 0; i < frm.length; i++) {
                if (frm.elements[i].name.indexOf('chklcitcustomer') != -1) {
                    if (frm.elements[i].checked == true) {
                        vCount++;
                    }
                }


            }
            if (vCount == 0) {

                alert('Please Select atleast One Customer')
                return false;

            }
            return true;
        }



        function lbsubmit_onclick() {

        }

    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Incentive Data</asp:Label>
            </td>
        </tr>
        <tr>
          
            <td valign="top" width="20%" align="left" style="height: 110px">
                <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
            </td>
        
            <td valign="top" style="height: 110px" bgcolor="#eeeeee">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                            <div runat="server" id="d1" style="overflow: auto; position: absolute; height: 100px;
                                border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                width: 555px; border-bottom: black 1px solid; background-color: transparent;">
                                <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                    RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                    RepeatColumns="4" AutoPostBack="true">
                                </asp:CheckBoxList>
                            </div>
                        </td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                                ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                Text="Select All" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
     
       <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">3 Man Crew<font color="red"><b></b></font>
                </span>
            </td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee" >
                <asp:CheckBox ID="chkCrew" runat="server" 
                    AutoPostBack="true" class="normalTextSmallerBold" /> 
                     
            </td>
           
            
        </tr>
    
  
      
       
         <tr id="yrmonthrow" runat="server">
            <td valign="top" align="left" style="width: 321px">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label2" runat="server" Text="Date"></asp:Label><font color="red"><b>*</b>&nbsp;&nbsp;&nbsp;&nbsp;</span>
            </td>
            <td valign="top" class="normalTextSmallerbold">
            <asp:Label ID="lblmonth" runat="server" Text="Month : "></asp:Label>
                <asp:DropDownList ID="ddlmonth" runat="server" Width="100px" AutoPostBack="true" >
                </asp:DropDownList>
             <asp:Label ID="lblyear" runat="server" Text="Year : " ></asp:Label>
             <asp:DropDownList ID="ddlYear" runat="server" Width="100px" AutoPostBack="true">
                </asp:DropDownList>
                <asp:Label ID="lbldisplay" runat="server" Visible="false" ForeColor="red"></asp:Label>
            </td>
            
        </tr>
         
       

        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;
                        </td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px" onclick="return lbsubmit_onclick()">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../default.aspx');">
                        </td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
        <td valign="top" colspan="2">
                <span class="normalTextSmaller" ><font color="red"><b>* 3 Man Crew is Applicable only for CHENNAI - MYLAPORE,CHEN - VELLORE & BANGALORE.</b></font></span>&nbsp;
            </td>
        <%--<asp:Label ID="Label1" Font-Bold="false" Font-Size="Smaller"  runat="server" Text="3 Man Crew is Applicable only for CHENNAI - MYLAPORE,CHEN - VELLORE & BANGALORE." ForeColor="Red" ></asp:Label>--%>
   
        </tr>
        
    </table>
</asp:Content>
