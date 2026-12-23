<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.BillCheckReport" CodeFile="BillCheckReport.aspx.vb"   MasterPageFile="~/MPBASSMain.master"%>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
     &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">MIS</font>
      <img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">ATM Bill Check</font>      
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
   <script language="javascript">
    function SelectAll(chkVal, idVal,conName) 
			    {
				    var conlength = conName.length;
				    var frm = document.forms[0];
    				
				    if (idVal.indexOf('conName') != -1 && chkVal == true)					
					      alert(5)
						    for (i=0; i<frm.length; i++) {
								    if (idVal.indexOf (idVal) != -1 && frm.elements[i].name.indexOf(conName) != -1) {
										    if(chkVal == true) {										       
											    frm.elements[i].checked = true; 
										     } 
										    else  {
											    frm.elements[i].checked = false; 
										    }
									     } 
							    } 
	   	   	    }   	   	
    	   	  
    </script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">BAIPL ATM Bill Check Report</asp:Label></td>
        </tr>
       
         <tr>
            <td  valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Service Customer<font color="red"> <b></b></font></span></td>
            <td valign="top" style="height: 110px" >
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
             <tr>
                <td width="85%">
                        <div id="divcustomer" runat=server style="overflow: auto; position: absolute; height: 100px;
                                                    border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                                                    width: 555px; border-bottom: black 1px solid; background-color: transparent;" >
                <asp:CheckBoxList ID="chklcustomer" CssClass="normalTextSmaller" runat="server" AutoPostBack =false  DataTextField="customername" DataValueField="customerid" RepeatColumns=3 RepeatLayout=Table RepeatDirection=Horizontal ></asp:CheckBoxList>
            </div>
            </td>
            <td align="right" valign="middle" width="15%"  >
                    <asp:CheckBox ID="chkallcustomer" runat=server Text="All" AutoPostBack=false CssClass="normalTextSmallerBold" onClick="javascript:SelectAll(this.checked,this.id,'chklcustomer');"  />
                 </td>
            </tr>
            </table>
            
        </td>

        </tr>
        <tr>
            <td  valign="top" align="left" width="189">
               <span class="normalTextSmallerBold">LOB<font color="red"> <b></b></font></span></td>
            <td valign="top" bgcolor="#eeeeee" style="height: 110px" >
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
             <tr>
                <td width="85%">
               <div id="divlob" runat=server style="overflow: auto; position: absolute; height: 100px;
                   border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                   width: 555px; border-bottom: black 1px solid; background-color: transparent;" >
                        <asp:CheckBoxList ID="chkllob" runat="server" CssClass="normalTextSmaller" AutoPostBack =true  DataTextField="lob" DataValueField="lobid" RepeatLayout=Table RepeatColumns=5 RepeatDirection=Horizontal></asp:CheckBoxList>
            </div>
            </td>
            <td align="right" valign="middle" width="15%"  >
                    <asp:CheckBox ID="chkalllob" runat=server Text="All" AutoPostBack=true CssClass="normalTextSmallerBold" onClick="javascript:SelectAll(this.checked,this.id,'chkllob');" />
                 </td>
            </tr>
            </table>
            
           </td>

        </tr>
        <tr>
            <td  valign="top" align="left" width="189">
               <span class="normalTextSmallerBold">Service Group<font color="red"> <b></b></font></span></td>
            <td valign="top" style="height: 110px" >
             <table width="100%" border="0" cellspacing="0" cellpadding="0">
             <tr>
                <td width="85%">
                <div id="divservicegroup" runat=server style="overflow: auto; position: absolute; height: 100px;
                   border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                   width: 555px; border-bottom: black 1px solid; background-color: transparent;" >
                <asp:CheckBoxList ID="chklservicegroup" CssClass="normalTextSmaller" runat="server" AutoPostBack =true RepeatDirection=Horizontal  DataTextField="servicegroup"
                                DataValueField="servicegroupid" RepeatColumns=3 RepeatLayout=Table>
                            </asp:CheckBoxList>
                 </div>
                 </td>
                 <td align="right" valign="middle" width="15%"  >
                    <asp:CheckBox ID="chkallservicegroup" runat=server Text="All" AutoPostBack=true CssClass="normalTextSmallerBold" onClick="javascript:SelectAll(this.checked,this.id,'chklservicegroup');" />
                 </td>
                 </tr>
             </table>
           </td>
        </tr>
        <tr>
            <td  valign="top" align="left" width="189">
               <span class="normalTextSmallerBold">Service Sub Group<font color="red"> <b></b></font></span></td>
            <td valign="top" bgcolor="#eeeeee" style="height: 110px"  >
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
             <tr>
                <td width="85%">
                <div id="divservicesubgroup" runat=server style="overflow: auto; position: absolute; height: 100px;
                   border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                   width: 555px; border-bottom: black 1px solid; background-color: transparent;" >
                <asp:CheckBoxList ID="chklservicesubgroup" CssClass="normalTextSmaller" runat="server" AutoPostBack =true   DataTextField="servicesubgroup"
                                DataValueField="servicesubgroupid" RepeatDirection=Horizontal RepeatColumns=3 RepeatLayout=Table>
                            </asp:CheckBoxList>
                            </div>
                            </td>
                            <td align="right" valign="middle" width="15%"  >
                    <asp:CheckBox ID="chkallsubgroup" runat=server Text="All" AutoPostBack=true CssClass="normalTextSmallerBold" onClick="javascript:SelectAll(this.checked,this.id,'chklservicesubgroup');" />
                 </td>
                            </tr>
                            </table>
                            </td>
        </tr>
        
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">Service<font color="red"> <b></b></font></span></td>
            <td  valign="top" style="height: 110px"  >
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
             <tr>
                <td width="85%">
                <div id="divservice" runat=server style="overflow: auto; position: absolute; height: 100px;
                   border-right: black 1px solid; border-top: black 1px solid; border-left: black 1px solid;
                   width: 555px; border-bottom: black 1px solid; background-color: transparent;" >
                    <asp:CheckBoxList ID="chklservice" RepeatDirection=Horizontal  CssClass="normalTextSmaller" runat="server" DataTextField ="servicetype" DataValueField ="servicetypeid" RepeatColumns=3  RepeatLayout=Table>                  </asp:CheckBoxList>
                    </div>
                    </td>
                     <td align="right" valign="middle" width="15%"  >
                    <asp:CheckBox ID="chkallservice" runat=server Text="All" AutoPostBack=true CssClass="normalTextSmallerBold" onClick="javascript:SelectAll(this.checked,this.id,'chklservice');" />
                 </td>
                    </tr>
                    </table>
            </td>
            
            
        </tr>
        
         <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b></b></font></span></td>
            <td  valign="top" bgcolor="#eeeeee">
                       
                <asp:TextBox ID="txtfromdate" runat="server" ></asp:TextBox><span
                        class="normalTextSmallerBold">(dd/mm/yyyy) </span>
                 <asp:RegularExpressionValidator ID="rgtxtfromdate" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter proper Run Date Ex. 01/02/2006"
                       ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
            </td>
              
        </tr>
        <tr>
            <td valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">To Date<font color="red"> <b></b></font></span></td>
            <td  valign="top" >
            <asp:TextBox ID="txttodate" runat="server" ReadOnly=false></asp:TextBox><span
                        class="normalTextSmallerBold">(dd/mm/yyyy) </span></td>
              
        </tr>
            
              
      
        <tr>
            <td  valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" >
           <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
            <asp:ListItem >PDF</asp:ListItem>
            <asp:ListItem >HTML</asp:ListItem>
            <asp:ListItem >Excel</asp:ListItem>
                            </asp:DropDownList>     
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
                        Visible="False"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                        Visible="False"></asp:Label></font></td>
        </tr>
         <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!--#Include virtual="../../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
