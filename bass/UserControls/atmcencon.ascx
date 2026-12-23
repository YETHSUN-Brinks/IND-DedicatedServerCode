<%@ Control Language="vb" AutoEventWireup="false" Inherits="BASS.atmcencon" CodeFile="atmcencon.ascx.vb" %>
<script language="javascript">
<!--
  
  function myDropDownOnchange() {
    Page_BlockSubmit=false;
}
        ///////////////////////////////////////////////////////////////////    
        function confirmAction() 
        {
            if (confirm('Are You Want to go Add DropBox Cheque')) 
            {
                // window.open("../Rs/FrmAddDropBoxCheque.aspx?DailyRunAtmID=" + '<%=ViewState("Dailyrunatmid")%>');
                window.open("../Rs/FrmAddDropBoxCheque.aspx?DailyRunAtmID=" + '<%=Session("DailyRunAtmIdhr")%>' + "&Dailyrundate= " + '<%=Session("ActiverunDatehr")%>' + "&Dailyatmnumber= " + '<%=Session("AtmNumberhr")%>'  + "&Dailybilltocust= " + '<%=Session("billtocustomerhr")%>',"windowName",
                  "width=1200,height=600,scrollbars=no");
                return true;
            }
            else
            {
                return true;
            }
        }
        function funcheckpicknopick() 
        {
          alert("ff");
        }
function validateForm()
	{
	
	var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
    var starttime=document.getElementById('<%=txtat.ClientID%>');
    var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
    var stoptime=document.getElementById('<%=txtdepttime.ClientID%>');

    
        
		if (document.all.ctl00_CPH2_ATMC_ddluservice.value=="0")
		{
			document.all.ctl00_CPH2_ATMC_ddluservice.focus();
			alert("Please Select Service");
			return false;
		}
		
		
		
		if (<% =VehicleTypeId %> != <% =PublicTransport %> )
		{
		    if (document.all.ctl00_CPH2_ATMC_txtkm.value=="" || document.all.ctl00_CPH2_ATMC_txtkm.value=="0")
		    {
			    document.all.ctl00_CPH2_ATMC_txtkm.focus();
			    alert("Please Enter K.m.");
			    return false;
		    }
        }
		
		if (document.all.ctl00_CPH2_ATMC_txtat.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtat.focus();
			alert("Please Enter Arrival Time.");
			return false;
		}
		if (document.all.ctl00_CPH2_ATMC_txtstartdate.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtstartdate.focus();
			alert("Please Enter Arrival Date");
			return false;
		}
		 if (document.all.ctl00_CPH2_ATMC_txtstopdate.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtstoptdate.focus();
			alert("Please Enter Departure Date");
			return false;
		}
		
		    //alert(document.all.ctl00_CPH2_ATMC_txtkm.value) 
			inkm = document.getElementById("ctl00_CPH2_lblstartkm").innerHTML			
			//alert(inkm)
		    outkm = document.all.ctl00_CPH2_ATMC_txtkm.value
		 
		 if (parseInt(inkm) > parseInt(outkm))
   	        {
   	            alert(outkm + " K.M Should be Greater then " +inkm);
   	            document.all.ctl00_CPH2_ATMC_txtkm.focus();
   	           // alert(outkm)
   	            //alert(inkm)
   	           // alert("helo");
   	            return false;
   	            
            }
            
            //////////////////
            if (KmValidateRun1(document.all.ctl00_CPH2_ATMC_txtkm.value,"K.M.") == false)
			{
			return false ;
			}
            ////////////////
			
		if (document.all.ctl00_CPH2_ATMC_txtdepttime.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtdepttime.focus();
			alert("Please Enter Departure Time");
			return false;
		}
		
				
		   if (CheckDate(startdate,"Please Enter Proper Arrival Date")== false )
			{		
			return false ;
			}
			if (CheckDate(stopdate,"Please Enter Proper Departure Date")== false )
			{			
			return false ;
			}
		  
		 if (CheckTime('<%=txtdepttime.ClientID%>', "Please Enter Proper Departure time") == false)
			{			
			return false ;
			}
			if (CheckTime('<%=txtat.ClientID%>', "Please Enter Proper Arrival time") == false)
			{			
			return false ;
			}
			
			
			
//		 if (CheckTimeBetween(document.all.ctl00_CPH2_ATMC_txtat.value,document.all.ctl00_CPH2_ATMC_txtdepttime.value,"Arrival Time should  be less then Departure time")==false)
//		 	{
//		 	
//			return false ;
//			}
//		 if (TimeValidateRun(document.all.ctl00_CPH2_ATMC_txtat.value,"Arrival")==false)
//		 	{		 	
//			return false ;
//			}
//			//
//	   if (TimeValidateRun(document.all.ctl00_CPH2_ATMC_txtdepttime.value,"Depature")==false)
// 	    {
// 	        
//	        return false ;		    
//	    }
            
		 if (KmValidateRun1(document.all.ctl00_CPH2_ATMC_txtkm.value,"K.M.") == false)
			{
//			    alert("Hello iNside")
//				//	document.all.ctl00_CPH2_ATMC_txtkm.focus();	
//			return false ;
			}
			

        if (DateTimeValidation(startdate,starttime,stopdate,stoptime,"Arrival","Departure" ) == false)
			{		
			return false ;
			}
		if (DateTimeBetween1(startdate,starttime,"Arrival")==false)
		 	{		 
			return false ;
			}   
			/// Changes Made By Santosh R Dube on 17-11-08 (START.)                                    
			
					
//            if (document.all.ctl00_CPH2_ATMC_TxtSwapAmt.value=="" || document.all.ctl00_CPH2_ATMC_TxtSwapAmt.value=="0")
//		 {
//		 	document.all.ctl00_CPH2_ATMC_TxtSwapAmt.focus();
//			alert("Please Enter Swap Amt.");
//			return false;
//		}
		if (document.all.ctl00_CPH2_ATMC_ddluservice.value!="5")
		{
		if (document.all.ctl00_CPH2_ATMC_TxtReplAmt.value=="") //|| document.all.ctl00_CPH2_ATMC_TxtReplAmt.value=="0")
		{
		     document.all.ctl00_CPH2_ATMC_TxtReplAmt.focus();
			alert("Please Enter Replenish Amt.");
			return false;
		}
		}
        //if (ValidateWithPrevKm() == true) { return true;} else {return false;}

		if (Page_ClientValidate() == true){return true;}
	else{return false;} 
//		if (SwapAmtValidation() == false)
//			{
//			    return false;
//			}	
//			
//		if (SaveRepl() == false)
//			{
//			    return false;
//			}	
			
//		if (RepAmtValidation() == false)
//			{
//			    return false;
//			}	 								
		/// Changes Made By Santosh R Dube on 17-11-08 (End) 
	}
	
	function CloseSealAndAuditCountValidation()
	{
	    var objcloseseal;
	    var objauditcount;
	    objcloseseal=document.getElementById("ctl00_CPH2_ATMC_txtcloseseal");    
	    objauditcount=document.getElementById("ctl00_CPH2_ATMC_txtac");
	    var closeseal;
	    var auditcount;
	    closeseal=trim(objcloseseal.value);
	    auditcount=trim(objauditcount.value);
	    
	    
	    if (closeseal != null || auditcount != null)
	    {
	        if ( ( (closeseal == "") || (closeseal == null) ) && ( (auditcount != "") || (auditcount != null)  ))
	        {
    	        
	            alert('Please enter close seal');
	            return false;	        
	        }else if ( ( (closeseal != "") || (closeseal != null) ) && ( (auditcount == "") || (auditcount == null)  ))
	                {
	                    alert('Please enter audit count');        
	                    return false;
	                }	    
	    }
	    else
	    {
	      return true;
	    }
	}
	
	function trim(str)
	{    
	    if(!str || typeof str != 'string')        
	    return null;    
	    return str.replace(/^[\s]+/,'').replace(/[\s]+$/,'').replace(/[\s]{2,}/,' ');
	 }
	
	
	function validateFormWithCSAC()
	{	  	  
   
	var startdate=document.getElementById('<%=txtstartdate.ClientID%>');
    var starttime=document.getElementById('<%=txtat.ClientID%>');
    var stopdate=document.getElementById('<%=txtstopdate.ClientID%>');
    var stoptime=document.getElementById('<%=txtdepttime.ClientID%>');
		
	    if (document.all.ctl00_CPH2_ATMC_ddluservice.value=="0")
	    {
		    document.all.ctl00_CPH2_ATMC_ddluservice.focus();
		    alert("Please Select Service");
		    return false;
	    }
	    if (document.all.ctl00_CPH2_ATMC_txtstartdate.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtstartdate.focus();
			alert("Please Enter Arrival Date");
			return false;
		}
		 if (document.all.ctl00_CPH2_ATMC_txtstopdate.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtstopdate.focus();
			alert("Please Enter Depature Date");
			return false;
		}
		
		
		
        if (<% =VehicleTypeId %> != <% =PublicTransport %> )
		{
		    if (document.all.ctl00_CPH2_ATMC_txtkm.value=="" || document.all.ctl00_CPH2_ATMC_txtkm.value=="0")
		    {
			    document.all.ctl00_CPH2_ATMC_txtkm.focus();
			    alert("Please Enter K.m.");
			    return false;			
		    }		
        }
		
		if (document.all.ctl00_CPH2_ATMC_txtat.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtat.focus();
			alert("Please Enter Arrival Time");
			return false;
		}
		
		if (document.all.ctl00_CPH2_ATMC_txtdepttime.value=="")
		{
			document.all.ctl00_CPH2_ATMC_txtdepttime.focus();
			alert("Please Enter Departure Time");
			return false;			
		}
		
			
		 
		 if (CheckTime('<%=txtat.ClientID%>',"Please Enter Proper Arrival Time")== false )
			{
			return false ;			
			}
	  
		
		 if (CheckTime('<%=txtdepttime.ClientID%>', "Please Enter Proper Departure time") == false)
			{		
			return false ;
			}
			
			  
		
		 if (DateTimeBetween1(stopdate,stoptime,"Departure")==false)
		 	{		 
			return false ;
			}
    		  if (DateTimeBetween1(startdate,starttime,"Arrival")==false)
		 	{		 
			return false ;
			}     	

        if (CheckDate(startdate,"Please Enter Proper Arrival Date")== false )
			{
			
			return false ;
			}
			if (CheckDate(stopdate,"Please Enter Proper Departure Date")== false )
			{
			
			return false ;
			}
		 if (KmValidateRun1(document.all.ctl00_CPH2_ATMC_txtkm.value,"K.M.") == false)
			{
			return false ;
			}
            if(DateTimeValidation(startdate,starttime,stopdate,stoptime,"Arrival","Departure" ) == false)
			{		
			
			return false ;
			}
			
			 //////////////////
            if (KmValidateRun1(document.all.ctl00_CPH2_ATMC_txtkm.value,"K.M.") == false)
			{
			return false ;
			}
            ////////////////
            
	/// Changes Made By Santosh R Dube on 17-11-08 (START)                                    
			
					
//            if (document.all.ctl00_CPH2_ATMC_TxtSwapAmt.value=="" || document.all.ctl00_CPH2_ATMC_TxtSwapAmt.value=="0")
//		 {
//		 	document.all.ctl00_CPH2_ATMC_TxtSwapAmt.focus();
//			alert("Please Enter Swap Amt.");
//			return false;
//		}
//		
		if (document.all.ctl00_CPH2_ATMC_TxtReplAmt.value=="")// || document.all.ctl00_CPH2_ATMC_TxtReplAmt.value=="0")
		{
		     document.all.ctl00_CPH2_ATMC_TxtReplAmt.focus();
			alert("Please Enter Replenish Amt.");
			return false;
		}
       
		if (ValidateWithPrevKm() == true) { return true;} else {return false;}

		if (Page_ClientValidate() == true){return true;}
	else{return false;} 
//		if (SwapAmtValidation() == false)
//			{
//			    return false;
//			}	
//			
//			if (SaveRepl() == false)
//			{
//			    return false;
//			}	
			
//		if (RepAmtValidation() == false)
//			{
//			    return false;
//			}	 								
		/// Changes Made By Santosh R Dube on 17-11-08 (End)				  				
	}
	
	    /// Changes Made By Santosh R Dube on 17-11-08 (Start) 
	       	////	lbldramt		    	=  ctl00_CPH2_ATMC_lbldramt	        
             ////    TxtSwapAmt		=  ctl00_CPH2_ATMC_TxtSwapAmt      ctl00_CPH2_ATMS_TxtSwapAmt
              ////   TxtReplAmt		    =  ctl00_CPH2_ATMC_TxtReplAmt        ctl00_CPH2_ATMS_TxtReplAmt
	     
//				function RepAmtValidation()
//        		{		
//        		          var ReplAmt = document.getElementById("ctl00_CPH2_ATMC_TxtSwapAmt");	                
//                         var inamt =  ReplAmt.value;                        
//                          var LibAmt = document.getElementById("ctl00_CPH2_ATMC_lbldramt").innerHTML;	                
//                                                   
//         			     if (parseInt(inamt) > parseInt(LibAmt))
//   			                   {
//   			                         // alert (inamt);
//   			                        // alert(LibAmt);
//                        				alert( "Replenish Amount should  be  Less then "+ LibAmt );
////                        				alert(document.all.ctl00_CPH2_ATMC_TxtReplAmt);
//                        				document.all.ctl00_CPH2_ATMC_TxtReplAmt.focus();
//                        				 return false;
//			                    }	
//			            else
//		                         {  		                              
//		                              return true;   
//		                           }	           
//			   }
			   
			   //	 alert(document.all.ctl00_CPH2_ATMC_TxtSwapAmt.value);
			    //    alert(document.all.ctl00_CPH2_ATMC_TxtReplAmt.value);
			   			
			   	   			  	   	
			   		function SwapAmtValidation()
        		{		
//        		           var SwapAmt = document.getElementById("ctl00_CPH2_ATMC_TxtSwapAmt");	        
//                          var inamt =  SwapAmt.value;                        
//                          // alert(inamt);
////                          var RepAmt = document.getElementById("ctl00_CPH2_ATMC_TxtReplAmt");	                
//                         // alert(RepAmt.value + " asas") ;
////                          var mRepAmt = RepAmt.value;
//                         //alert(mRepAmt);
//                         var LibAmt = document.getElementById("ctl00_CPH2_ATMC_lbldramt").innerHTML;	                                          
//                                                                            
//         			     if (parseInt(LibAmt) < parseInt(inamt))
//         			                {               			                  
//                        				alert( "Swap Amount should  be  Less then "+ LibAmt );                        				
//                        				 document.all.ctl00_CPH2_ATMC_TxtSwapAmt.focus();
//    			                          return false;
//			                    }	
//			            else
//		                         {  				                                            
//		                              return true;   
//                                   }
                }
	
	   ///changes  by Santosh R Dube (Start) on 05-12-2008
      function getconfirmDelete()
	{
//		if (confirm("Do you want to cancel the reject request?")==true)
//			return true;
//		else 
//	     	return false;
	}
	
    function SaveRepl()
    {    
//             var ReplAmt = document.getElementById("ctl00_CPH2_ATMC_TxtReplAmt");	                
//             var inamt =  ReplAmt.value;                        
//             var LibAmt = document.getElementById("ctl00_CPH2_ATMC_lbldramt").innerHTML;	                
//             //alert(LibAmt ) 
//            // alert(inamt) 
//             //alert("Helo") 
//                                                   
//                //     var ReplAmt = document.getElementById("ctl00_CPH2_ATMS_TxtReplAmt");	                
//            //  var inamt =  ReplAmt.value;                                                  
//              //var LibAmt = document.getElementById("ctl00_CPH2_ATMS_lbldramt").innerHTML;	                
//                                                   
//         	    if (parseInt(inamt) > parseInt(LibAmt))
//   		           {
//   		                        if (getconfirmDelete() == false)
//			                              {
//			                              return false;
//			                              }
////           				alert( "Replenish Amount should  be  Less then "+ LibAmt );
//              				document.all.ctl00_CPH2_ATMC_TxtReplAmt.focus();
////            				 return  false;
//		            }	
//		    else
//		           {  		                              
//		                              return true;   
//		            }	                
    }
    	/// New changes  by Santosh R Dube (End) on 05-12-2008

	    function ValidateWithPrevKm() {
        
        var routeDt = new Date(document.getElementById("ctl00_CPH2_ATMC_lblRouteDp").innerHTML);
        var prevDep = new Date(document.getElementById("ctl00_CPH2_ATMC_lblPrevDep").innerHTML);
        var routeKm = document.getElementById("ctl00_CPH2_ATMC_lblRouteKm").innerHTML;
        var PrevKm = document.getElementById("ctl00_CPH2_ATMC_lblPrevKm").innerHTML;
        var finaldt = document.getElementById("ctl00_CPH2_ATMC_txtstartdate").value
        var dtArr = new Array(2);
        dtArr = finaldt.split("/");
        var dt = dtArr[1] + "/" + dtArr[0] + "/" + dtArr[2];
        var endDt = new Date(dt + " " + document.getElementById("ctl00_CPH2_ATMC_txtat").value);
        var IsNotFirst = document.getElementById("ctl00_CPH2_ATMC_lblIsNotFirst").innerHTML;
        var defkm = document.getElementById("ctl00_CPH2_ATMC_lblDefKm").innerHTML;
        var thiskm = document.getElementById("ctl00_CPH2_ATMC_txtkm").value;

        if (IsNotFirst == "TRUE") {
            var diff = endDt.getTime() - prevDep.getTime();
            if (diff > 0) {
                    var mindiff = (diff / 60000);
                    if (((thiskm-PrevKm) / mindiff) > defkm) {
                       alert('You have travelled ' + (thiskm - PrevKm) + ' km in ' + mindiff + ' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
                        return false;
                    }
                    else
                    { return true; }
             }
             else if (diff ==0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else {return true;}

        }
        else if (IsNotFirst == "FALSE") {           
            var diff = endDt.getTime() - routeDt.getTime();
             if (diff > 0) {
                            var mindiff = (diff / 60000);
           
                            if (((thiskm-routeKm)/ mindiff) > defkm) {
                                alert('You have travelled ' + (thiskm - routeKm) + ' km in ' + mindiff + ' minutes. Please verify and input correct KM reading or Arrival Time to complete this entry')
                                return false;
                            }
                            else
                            { return true; }
             }
              else if (diff ==0) {
                alert("Last departure time and current arrival time can not be same.")
                return false;
            } else {return true;}
        }
    }

//    function val()
//    {

//     if (1==1)
//     {

//         var rev = document.getElementById('regexpcloseseal');
//         alert(rev);
//       

//     }
//     else 
//     {
//    
//     }

//    

//    }
 



//-->




// function Km()
//         {
//            
//            var current = document.getElementById('<%=txtkm.ClientID%>').value;
//            //            var decimalpoint = current.lastIndexOf(".")
////            alert(current);
//            var parts = current.split(".");            
////            alert(parts);
//            if (parts[1] >= 2) {
//                alert("only one decimal places allowed ")
//                return false;
//                
//            }
//             return true;
//             
//            
//            

//        }


</script>
<table cellspacing="2" cellpadding="1" width="100%" border="0">
    <tr>
        <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
            <asp:Label ID="lbltitle" Text="Enter Cencon Atm Information" runat="server"></asp:Label>
            <asp:Label ID="lblDailyrunid" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteDp" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevDep" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblArrive" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblIsNotFirst" Style="display: none;" Text="FALSE" runat="server"></asp:Label>
            <asp:Label ID="lblDefKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblPrevKm" Style="display: none;" runat="server"></asp:Label>
            <asp:Label ID="lblRouteKm" Style="display: none;" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Bill to Customer</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:Label ID="txtbilltocust" runat="server" Width="230" CssClass="normalTextSmallerBold">
            </asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Atm Id</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:Label ID="lblatme" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:TextBox
                ID="lbldratmid" runat="server" Visible="False"></asp:TextBox>
            <asp:Label ID="lblcbrtype" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblupdate" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblrsid" runat="server" Visible="False"></asp:Label>
            <asp:Label ID="lblgrpid" Text="0" runat="server" CssClass="normalTextSmallerBold"
                Visible="false"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Service</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:DropDownList ID="ddluservice" runat="server" Width="230" DataValueField="servicetypeid"
                DataTextField="servicetype" onchange="Page_BlockSubmit = false;" CssClass="fr2"
                AutoPostBack="True">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Atm Off 1</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:Label ID="lblatmoff1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
            <asp:Label ID="lblatmoffice1id" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblvehicletypeid" runat="server" Visible="false"></asp:Label>
            <asp:Label Visible="False" ID="txtstarttime" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                ID="txtstoptime" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%" style="height: 26px">
            <span class="normalTextSmallerBold">Km </span>
        </td>
        <td valign="top" align="left" width="70%" style="height: 26px">
            <asp:TextBox ID="txtkm" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RegularExpressionValidator ID="Regkn" runat="server" ControlToValidate="txtkm"
                ValidationGroup="VALID" ErrorMessage="Allow one decimal digit" ValidationExpression="^\d+(?:\.\d{0,1})?$"
                CssClass="normalTextSmaller"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%" style="height: 26px">
            <span class="normalTextSmallerBold">Arrival Date </span>
        </td>
        <td valign="top" align="left" width="70%" style="height: 26px" bgcolor="#eeeeee">
            <asp:TextBox ID="txtstartdate" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%" style="height: 26px">
            <span class="normalTextSmallerBold">Arrival Time</span>
        </td>
        <td valign="top" align="left" width="70%" style="height: 26px">
            <asp:TextBox ID="txtat" runat="server" CssClass="fr2" bgcolor="#eeeeee"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Departure Date </span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtstopdate" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Departure Time</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtdepttime" runat="server" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Liability Amt</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <%--<asp:Label id="lbldramt"  CssClass=normalTextSmallerBold  Runat=server></asp:Label>--%>
            <asp:TextBox ID="lbldramt" CssClass="fr2" MaxLength="10" Text="0" runat="server"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Swap Amt</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="TxtSwapAmt" MaxLength="10" runat="server" Text="0" CssClass="fr2"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Replenish Amt</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="TxtReplAmt" MaxLength="10" runat="server" CssClass="fr2"></asp:TextBox>
            <asp:RequiredFieldValidator ID="reqid" ValidationGroup="VALID" runat="server" ControlToValidate="TxtReplAmt"
                Display="Dynamic" CssClass="normalTextSmallerBold" ErrorMessage="Please enter replenishment amount "></asp:RequiredFieldValidator>
            <asp:RangeValidator ID="rangid" runat="server" ControlToValidate="TxtReplAmt" MinimumValue="1"
                MaximumValue="999999999999" Type="Double" Display="Dynamic" CssClass="normalTextSmallerBold"
                ErrorMessage="Replenishment amount should be greater than 0 " ValidationGroup="VALID"></asp:RangeValidator>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Close Seal</span>
        </td>
        <td valign="top" align="left" width="70%">
            <asp:TextBox ID="txtcloseseal" runat="server" CssClass="fr5"   
                 > </asp:TextBox>
                

            <asp:Label ID="lblcloseseal" Text="N/A Lock Not Open" CssClass="normalTextSmallerBold"
                ForeColor="red" runat="server"></asp:Label>
            <asp:RequiredFieldValidator ID="reqfcloseseal" runat="server" ControlToValidate="txtcloseseal"
                ErrorMessage="Please enter Close Seal" Display="Dynamic" CssClass="normalTextSmallerBold"
                ValidationGroup="VALID"></asp:RequiredFieldValidator>

             <%--   <asp:RegularExpressionValidator ID="regexpcloseseal" runat="server" ControlToValidate="txtcloseseal"
                 Display="Dynamic"  
                CssClass="normalTextSmallerBold"   ValidationGroup="VALID"></asp:RegularExpressionValidator>--%>

            <asp:RegularExpressionValidator ID="regexpcloseseal" runat="server" ControlToValidate="txtcloseseal" 
                ErrorMessage="Please enter only two digit positive numbers" Display="Dynamic"
                CssClass="normalTextSmallerBold" ValidationExpression="^\d{2,2}$" ValidationGroup="VALID"></asp:RegularExpressionValidator>

          <asp:RegularExpressionValidator ID="regexpcloseseal2" runat="server" ControlToValidate="txtcloseseal"
                ErrorMessage="Please enter only four digit positive numbers" Display="Dynamic"
                CssClass="normalTextSmallerBold" ValidationExpression="^\d{4,4}$" ValidationGroup="VALID"></asp:RegularExpressionValidator> 


            <input id="lockopen" runat="server" type="hidden" />
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%">
            <span class="normalTextSmallerBold">Audit Count</span>
        </td>
        <td valign="top" align="left" width="70%" bgcolor="#eeeeee">
            <asp:TextBox ID="txtac" runat="server" CssClass="fr5"></asp:TextBox>
            <asp:Label ID="lblac" Text="N/A Lock Not Open" CssClass="normalTextSmallerBold" ForeColor="red"
                runat="server"></asp:Label>
            <asp:RequiredFieldValidator ID="reqfac" runat="server" ControlToValidate="txtac"
                ErrorMessage="Please enter Audit Count" Display="Dynamic" CssClass="normalTextSmallerBold"
                ValidationGroup="VALID"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="regexpac" Display="Dynamic" runat="server" ControlToValidate="txtac"
                ErrorMessage="Please enter only four digit positive numbers" CssClass="normalTextSmallerBold"
                ValidationExpression="^\d{4,4}$" ValidationGroup="VALID"></asp:RegularExpressionValidator>
        </td>
    </tr>
    <tr>
        <td valign="top" align="left" width="30%" style="height: 22px">
            <span class="normalTextSmallerBold">Counted </span>
        </td>
        <td valign="top" align="left" width="70%" style="height: 22px">
            <asp:CheckBox ID="cbCompleted" runat="server" CssClass="fr2" Checked="True"></asp:CheckBox>
        </td>
    </tr>
    <tr>
        <td>
        </td>
    </tr>
    <tr>
        <td valign="middle" align="left" width="30%">
        </td>
        <td valign="middle" align="left" width="70%">
            <asp:Button ID="btnsubmit" ValidationGroup="VALID" runat="server" Text="Submit">
            </asp:Button>&nbsp;
            <asp:Button ID="btnsubmitclose" runat="server" Text="Submit & Close"></asp:Button>&nbsp;
            <input onclick="cancelme('rslist.aspx')" type="button" value="Cancel">
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <asp:Label ID="lblmesg" Font-Size="Small" CssClass="normaltextsmaller" runat="server"></asp:Label>
        </td>
    </tr>
</table>
