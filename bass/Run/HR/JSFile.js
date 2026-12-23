//======================================
//======================================
//============DO NOT REMOVE=============
//======================================
// Created by Rajib Ahmed
// From ProgTalk.com
//======================================
//======================================
//======================================
var req;
var CurrentDIV;
var isslm=false;
//var atmid;
//var customerid;
//Set up to use javascript to call pages
//You do not need to change anything here
function Initialize()
{ 
try
	{
		req = new ActiveXObject("Msxml2.XMLHTTP");
	}
	catch(e)
	{
		try
		{
			req = new ActiveXObject("Microsoft.XMLHTTP");
		}
		catch(oc)
		{
			req = null;
		}
	}

	if( !req && typeof XMLHttpRequest != "undefined" )
	{
		req = new XMLHttpRequest();
	}
} 

//sends the query to desired page, and returns to div autocomplete
//based on what the user typed
//key paramater has what the user typed.
//div paramater states, which div to stick the data back to.

function SendQuery(key, MyDiv, url, objHiddenFiels,PassFlg) {

   var HiddenFile = document.getElementById(objHiddenFiels)
   HiddenFile.value = 0;
   customerid = document.getElementById(objHiddenFiels).value;   
   if ( key == null || key.length == 0 )
	    {
		    document.getElementById(MyDiv).innerHTML = "";
		    HideDiv(MyDiv);
		    return;
	    }
	CurrentDIV = MyDiv;
	Initialize(); 	
	//var url= url + "&k=" + key + "&MyDiv=" + MyDiv + "&cid=" + customerid + PassFlg ;	
	var ExtraFlg = Extflag();
	//alert(ExtraFlg)
	var url= url + "&k=" + key + "&MyDiv=" + MyDiv + "&cid=" + customerid + PassFlg + ExtraFlg;
	//alert(url)		
		
	if( req != null)
	    {   
	        req.onreadystatechange = ProcessAtmNumber;
		    req.open("POST", url, true);
		    req.send(null);		    
        }  
}


function SendAtmQuery(key, MyDiv, url, objHiddenFiels)
{
    var HiddenFile = document.getElementById(objHiddenFiels)
    HiddenFile.value = 0;
    customerid = document.getElementById(objHiddenFiels).value; 
    //alert(customerid);
          
       if ( key == null || key.length == 0 )
	    {   customerid = 0;	        
		    document.getElementById(MyDiv).innerHTML = "";
		    HideDiv(MyDiv);
		    return;
	    }
	    
	CurrentDIV = MyDiv;
	Initialize(); 		
	var ExtraFlg = Extflag();	
	var url= url + "&k=" + key + "&MyDiv=" + MyDiv + "&cid=" + customerid + ExtraFlg;
		
	if( req != null)
	    {   req.onreadystatechange = ProcessAtmNumber;
		    req.open("POST", url, true);
		    req.send(null);   		
        }
    
}

function Extflag()
{   BillCustomer = document.getElementById("TxtBillCust").value;
    BillCustomerid = document.getElementById("hidBillCustid").value;
   
    Customer = document.getElementById("TxtCustomer").value;
	Customerid = document.getElementById("hidCustid").value;
	
	StopName = document.getElementById("TxtStopName").value;
    StopNameid = document.getElementById("HidStopId").value;
   
    SiteName = document.getElementById("TxtSiteName").value;
	SiteNameid = document.getElementById("HidSiteName").value;
	
	Atm = document.getElementById("TxtAtm").value;
	Atmid = document.getElementById("HidAtmid").value;

	RunTypeId = document.getElementById("hidruntypeid").value;	
	
    var flg = "&billcust="+BillCustomer+"&billcustid="+BillCustomerid+"&cust="+Customer+"&custid="+Customerid+"&StopName="+StopName+"&StopNameid="+StopNameid+"&SiteName="+SiteName+"&SiteNameid="+SiteNameid+"&Atm="+Atm+"&Atmid="+Atmid;
	return flg;
}

function ProcessTechnicianName()
{
	if (req.readyState == 4)
	{alert(req.responseText)
		// only if "OK"
		if (req.status == 200)
		{  
		  	if(req.responseText=="")
		  	{
		  	    document.getElementById("lblistprob").focus();
			}
			else
			{
			    
				document.getElementById("dvtechnicianname").innerHTML="";
				document.getElementById("dvtechnicianname").innerHTML =req.responseText;
			}
		}
		else
		{
			document.getElementById(CurrentDIV).innerHTML=
				"There was a problem retrieving data:<br>"+req.statusText;
		}
	}
}


//checks is status was good
function ProcessAtmNumber()
{    
	if (req.readyState == 4)
	{
		// only if "OK"
		if (req.status == 200)
		{   //alert(req.responseText);
		
		  	if(req.responseText=="")
		  	{
		  	    
		  	    HideDiv(CurrentDIV);
		  	    //document.getElementById("dverror").style.display="block";
		  	    //document.getElementById("lblerratmnumber").innerText="Please Enter Proper Atm Number";
//		  	    alert("Please Enter Proper Atm Number.");
		  	}
			else
			{   // alert(req.responseText);				
				// document.getElementById("dverror").style.display="none";
		  	    // document.getElementById("lblerratmnumber").value="";
				ShowDiv(CurrentDIV);
				document.getElementById(CurrentDIV).innerHTML =req.responseText;
				
				//alert(document.getElementById("notifyby").options.length);  
				//document.getElementById("divnotifyby").innerHTML="";
				//document.getElementById("divnotifyby").innerHTML =req.responseText;				
				//alert(document.getElementById("ddlnotifyby").  
				
			}
		}
		else
		{
			document.getElementById(CurrentDIV).innerHTML=
				"There was a problem retrieving data:<br>"+req.statusText;
		}
	}
}

//checks is status was good
function ProcessCallNotify()
{
	if (req.readyState == 4)
	{
		// only if "OK"
		if (req.status == 200)
		{  
		  	if(req.responseText=="")
		  	{
		  	    HideDiv(CurrentDIV);
		  	    alert("Please select proper atmnumber.");
		  	    document.getElementById("txtatmnumber").focus();
			}
			else
			{
			    
			    var objRequest = req.responseText
                var objSplit = objRequest.split("~");
                
                
				document.getElementById("divnotifyby").innerHTML="";
				document.getElementById("divnotifyby").innerHTML =objSplit[0];
				
				
				if (document.getElementById("notifyby").options.length == 0)
			    {
			        objnotifyby=document.getElementById("notifyby");
			        var opt=document.createElement('option');
			        objnotifyby.options.add(opt);
			        opt.text="--Select--";
			        opt.value="0";
			    }
				
				objnotifyby=document.getElementById("notifyby").options;
				document.getElementById("hdnnotifybysave").value = objnotifyby[objnotifyby.selectedIndex].value;
				
				document.getElementById("hdnatmidsave").value=document.getElementById("hidatmid").value
				
				
				if(isslm == true)
				{
				    document.getElementById("dvtechnicianname").innerHTML="";
				    document.getElementById("dvtechnicianname").innerHTML =objSplit[1];
				    objtechname=document.getElementById("tech").options;
				    if (objtechname.length == 0)
			        {   
			            objtech=document.getElementById("tech");
			            var opt1=document.createElement('option');
			            objtech.options.add(opt1);
			            opt1.text="--Select--";
			            opt1.value="0";
			        }else{document.getElementById("hdntechnamesave").value=objtechname[objtechname.selectedIndex].value}
				}else{document.getElementById("hdntechnamesave").value=0}
				
			    
								
			
				
			}
		}
		else
		{
			document.getElementById(CurrentDIV).innerHTML=
				"There was a problem retrieving data:<br>"+req.statusText;
		}
	}
}

function ShowDiv(divid)
{
    
    if (document.layers) 
    {
       document.layers[divid].display="block";
    }
    else 
    {
        document.getElementById(divid).style.display="block";
        document.getElementById(divid).style.height="100PX";
        document.getElementById(divid).style.width="200PX";
    }    
}

function HideDiv(divid)
{
	if (document.layers) document.layers[divid].display = "none";
	else document.getElementById(divid).style.display="none";
	//alert("hide");		
}

function HideAllDiv()
{
    var DivAutoCompleteCategory1 = "DivAutoCompleteCategory1";
    if (document.layers) document.layers[DivAutoCompleteCategory1].display = "none";
	else document.getElementById(DivAutoCompleteCategory1).style.display="none";	
	
    var DivCustomer = "DivCustomer";
    if (document.layers) document.layers[DivCustomer].display = "none";
	else document.getElementById(DivCustomer).style.display="none";	
	
    var DivStopName = "DivStopName";
    if (document.layers) document.layers[DivStopName].display = "none";
	else document.getElementById(DivStopName).style.display="none";	
	
    var DivAtm = "DivAtm";
    if (document.layers) document.layers[DivAtm].display = "none";
	else document.getElementById(DivAtm).style.display="none";	
	
    var DivSiteName = "DivSiteName";
    if (document.layers) document.layers[DivSiteName].display = "none";
	else document.getElementById(DivSiteName).style.display="none";
	// SetValue()
}


function SetValue()
{
    BillCustomer = document.getElementById("TxtBillCust");
    BillCustomerid = document.getElementById("hidBillCustid");   
    alert("hi");
    BillCustomerid.value = 0
    //alert("j1");
    Customer = document.getElementById("TxtCustomer");
	Customerid = document.getElementById("hidCustid");	
	StopName = document.getElementById("TxtStopName");
    StopNameid = document.getElementById("HidStopId");   
    SiteName = document.getElementById("TxtSiteName");
	SiteNameid = document.getElementById("HidSiteName");	
	Atm = document.getElementById("TxtAtm");
	Atmid = document.getElementById("HidAtmid");		
}

function SetTextboxBck( TextboxID, data, MyDiv,value )
{
    document.getElementById(TextboxID).value = data;   
    
//    document.getElementById("hidatmid").value = value;   
//    if (!document.getElementById("hdnatmid")){
        document.getElementById(TextboxID).focus();
//    }
 
    if ( MyDiv.length > 0 )
    {
        HideDiv( MyDiv );
    }
}

function SetTextbox( TextboxID,HiddenFiledId ,data, MyDiv,value )
{
    document.getElementById(TextboxID).value = data;
    document.getElementById(HiddenFiledId).value = value;   
    
//    if (!document.getElementById("hdnatmid")){
        document.getElementById(TextboxID).focus();
//    }
 
    if ( MyDiv.length > 0 )
    {
        HideDiv( MyDiv );
    }
}

function PBar(divid)
{
    document.getElementById("lblprocess").innerHTML="<img src='Images/ajax-loader.gif'>";
    //HideDiv(divid);
}

function TechPanel(MyDiv)
{
    len=document.getElementById("ddlcalltype").length;
    i=0
    for (i=0;i<len;i++ )
    {
        if (document.getElementById("ddlcalltype")[i].selected)
        {
            val=document.getElementById("ddlcalltype")[i].value;
            var result=val.split("~");
            if (result[1] == 1) 
                //{document.getElementById('divtech').style.visibility = 'visible';}
                {document.getElementById(MyDiv).style.display="block"; return true;}
            else
                //{document.getElementById('divtech').style.visibility = 'hidden';}
                {document.getElementById(MyDiv).style.display="none"; return false;}
        }
    }
}

function MoveOption(objSourceElement, objTargetElement)    
        {
            //alert("hiiii");
            //alert(objSourceElement);
            var aryTempSourceOptions = new Array();      
            var x = 0;               
            //looping through source element to find selected options        
            for (var i = 0; i < objSourceElement.length; i++) {            
                if (objSourceElement.options[i].selected) {    
                    //need to move this option to target element  
                    var intTargetLen = objTargetElement.length++;    
                    
                    objTargetElement.options[intTargetLen].text = objSourceElement.options[i].text;     
                    objTargetElement.options[intTargetLen].value = objSourceElement.options[i].value;
                }
                else
                {           
                //storing options that stay to recreate select element      
                    var objTempValues = new Object();              
                    objTempValues.text = objSourceElement.options[i].text;     
                    objTempValues.value = objSourceElement.options[i].value;      
                    aryTempSourceOptions[x] = objTempValues;        
                    x++;     
                       }  
                }            
                 //resetting length of source    
                objSourceElement.length = aryTempSourceOptions.length;     
                //looping through temp array to recreate source select element      
                for (var i = 0; i < aryTempSourceOptions.length; i++) {      
                    objSourceElement.options[i].text = aryTempSourceOptions[i].text;      
                    objSourceElement.options[i].value = aryTempSourceOptions[i].value;      
                    objSourceElement.options[i].selected = false;     
            }   
        }    
        
        
        
function SendProblemCodeQuery(url,MyDiv)
{
    if (TechPanel(MyDiv) == true) {isslm=true;} else {isslm=false;}
    
    Initialize(); 
    var url= url + "&calltypeid=" +  GetCallTypeId();
    if( req != null)
	{
	    
		req.onreadystatechange = ProcessProblemCode;
		req.open("POST", url, true);
		req.send(null);
	}

}

function GetCallTypeId()
{
    len=document.getElementById("ddlcalltype").length;
    i=0
    for (i=0;i<len;i++ )
    {
        if (document.getElementById("ddlcalltype")[i].selected)
        {
            val=document.getElementById("ddlcalltype")[i].value;
            return val;
        }
    }
}
        
        
function ProcessProblemCode()
{
	if (req.readyState == 4)
	{
		// only if "OK"
		if (req.status == 200)
		{  
		  	if(req.responseText=="")
		  	{
		  	    document.getElementById("lblistprob").focus();
			}
			else
			{
			
				document.getElementById("dvproblemcode").innerHTML="";
				document.getElementById("dvproblemcode").innerHTML =req.responseText;
			}
		}
		else
		{
			document.getElementById(CurrentDIV).innerHTML=
				"There was a problem retrieving data:<br>"+req.statusText;
		}
	}
}

function SendDateTimeQuery(url)
{

    Initialize(); 
    var url= url; 
    if( req != null)
	{
	    
		req.onreadystatechange = ProcessCurrentDateTime;
		req.open("POST", url, true);
		req.send(null);
	}

}


function ProcessCurrentDateTime()
{
	if (req.readyState == 4)
	{
		// only if "OK"
		if (req.status == 200)
		{  
		  	if(req.responseText=="")
		  	{
		  	    document.getElementById("lblistprob").focus();
			}
			else
			{
			    var CurrDateTime=req.responseText
			    var splitResult=CurrDateTime.split("~")
			    
			    AddRecord(splitResult[0],splitResult[1])
			}
		}
		else
		{
			document.getElementById(CurrentDIV).innerHTML=
				"There was a problem retrieving data:<br>"+req.statusText;
		}
	}
}




var SIndex=0;
var tot;
var count=0;	

function remove1(objCount){
				//alert(SIndex)				
				eval("NASCODE"+objCount+".innerHTML=''")				
				tot=parseInt(tot)-1
				count=parseInt(count)-1
				SIndex=parseInt(SIndex)-1
				//alert(tot + '- After Remove')
				
				if ((parseInt(tot))== 0){NASHEAD.innerHTML='';count=0;SIndex=0;}
				document.getElementById("hdncalltypeid").value=""
	            document.getElementById("hdncustomerid").value=""
	            document.getElementById("hdnatmnumber").value=""
	            document.getElementById("hdndowndate").value=""
	            document.getElementById("hdndowntime").value=""
	            document.getElementById("hdnnotifydate").value=""
	            document.getElementById("hdnnotifytime").value=""
	            document.getElementById("hdnnotifyby").value=""
	            document.getElementById("hdnticketno").value=""
	            document.getElementById("hdntechnicianid").value=""
	            document.getElementById("hdntechdate").value=""
	            document.getElementById("hdntechtime").value=""
	            document.getElementById("hdntecharrdate").value=""
	            document.getElementById("hdntecharrtime").value=""
	            document.getElementById("hdnworkno").value=""
	            document.getElementById("hdnproblemcode").value=""
	            if (tot == 0)
				{
				  document.getElementById("button1").disabled=true;
	              document.getElementById("btnsubmit").disabled=true;
				}
									
				for(i=0;i<=tot;i++){
					if (eval("document.all.txtcalltypeclient" + i)){										
						    document.getElementById("hdncalltypeid").value = document.getElementById("hdncalltypeid").value + eval("document.all.txtcalltypeclient"+i+".value") + ","
	                        document.getElementById("hdncustomerid").value = document.getElementById("hdncustomerid").value + eval("document.all.txtcustomerclient"+i+".value") + ","
	                        document.getElementById("hdnatmnumber").value=document.getElementById("hdnatmnumber").value + eval("document.all.txtatmnumberclient"+i+".value") + ","
	                        document.getElementById("hdndowndate").value=document.getElementById("hdndowndate").value + eval("document.all.txtdowndateclient"+i+".value") + ","
	                        document.getElementById("hdndowntime").value=document.getElementById("hdndowntime").value + eval("document.all.txtdowntimeclient"+i+".value") + ","
	                        document.getElementById("hdnnotifydate").value=document.getElementById("hdnnotifydate").value + eval("document.all.txtnotifydateclient"+i+".value") + ","
	                        document.getElementById("hdnnotifytime").value=document.getElementById("hdnnotifytime").value + eval("document.all.txtnotifytimeclient"+i+".value") + ","
	                        document.getElementById("hdnnotifyby").value=document.getElementById("hdnnotifyby").value + eval("document.all.txtnotifybyclient"+i+".value") + ","
	                        document.getElementById("hdnticketno").value=document.getElementById("hdnticketno").value + eval("document.all.txtticketnoclient"+i+".value") + ","
	                        document.getElementById("hdntechnicianid").value=document.getElementById("hdntechnicianid").value + eval("document.all.txttechnicianidclient"+i+".value") + ","
	                        document.getElementById("hdntechdate").value=document.getElementById("hdntechdate").value + eval("document.all.txttechdateclient"+i+".value") + ","
	                        document.getElementById("hdntechtime").value=document.getElementById("hdntechtime").value + eval("document.all.txttechtimeclient"+i+".value") + ","
	                        document.getElementById("hdntecharrdate").value=document.getElementById("hdntecharrdate").value + eval("document.all.txttecharrdateclient"+i+".value") + ","
	                        document.getElementById("hdntecharrtime").value=document.getElementById("hdntecharrtime").value + eval("document.all.txttecharrtimeclient"+i+".value") + ","
	                        document.getElementById("hdnworkno").value=document.getElementById("hdnworkno").value + eval("document.all.txtworknoclient"+i+".value") + ","
	                        document.getElementById("hdnproblemcode").value=document.getElementById("hdnproblemcode").value + eval("document.all.txtproblemcodeclient"+i+".value") + ","
	                        document.getElementById("hdncount").value = parseInt(document.getElementById("hdncount").value) - 1
	               	}
				}		
			}
			
function AddRecord(CurrDate,CurrTime)
{
 if (MyValidation(CurrDate,CurrTime))
 {
    var objcalltype = document.all.ddlcalltype.options
	var objcustomer = document.all.ddlcustomer.options
	var objatmnumber = document.all.txtatmnumber
	var objdowndate = document.all.txtdowndate
	var objdowntime = document.all.txtdowntime
	var objnotifyby = document.all.notifyby.options
	var objticketno = document.all.txtticketnumber
	var objtechname;
	if (isslm == true) {objtechname=document.all.tech.options} else {objtechname=document.all.ddltechnicianname.options}
	var objtechdate=document.all.txttechdate
	var objtechtime=document.all.txttechtime
	var objtecharrdate=document.all.txttecharrivaldate
	var objtecharrtime=document.all.txttecharrivaltime
	var objtechworkno=document.all.txtworkno
	var objnotifydate=document.all.lblnotifydatebind
	var objnotifytime=document.all.lblnotifytimebind
	
		
	var objcalltypetxt=objcalltype[objcalltype.selectedIndex].text
	var objcustomertxt=objcustomer[objcustomer.selectedIndex].text
	var objatmnumbertxt=objatmnumber.value
	var objdowndatetxt= objdowndate.value
	var objdowntimetxt= objdowntime.value
	var objnotifybytxt=objnotifyby[objnotifyby.selectedIndex].text
	var objticketnotxt= objticketno.value
	
	var objcalltypeval=objcalltype[objcalltype.selectedIndex].value
	var objcustomerval=objcustomer[objcustomer.selectedIndex].value
	var objatmnumberval=document.getElementById("hidatmid").value
	var objdowndateval= objdowndate.value 
	var objdowntimeval= objdowntime.value
	var objnotifydateval = objnotifydate.innerText
	var objnotifytimeval =objnotifytime.innerText
	var objnotifybyval=objnotifyby[objnotifyby.selectedIndex].value
	var objticketnoval=objticketno.value
	var objtechnameval=objtechname[objtechname.selectedIndex].value
	var objtechdateval=objtechdate.value
	var objtechtimeval=objtechtime.value
	var objtecharrdateval=objtecharrdate.value
	var objtecharrtimeval=objtecharrtime.value
	var objtechworknoval=objtechworkno.value
	//var objval= objcalltypeval + objcustomerval + objatmnumberval + objdowndateval + objdowntimeval +objnotifydateval + objnotifytimeval + objnotifybyval + objticketnoval
	var objval= objatmnumberval + objdowndateval + objdowntimeval
	
	 document.getElementById("button1").disabled=false;
	 document.getElementById("btnsubmit").disabled=false;
	
	
	var CurrentDate =  objnotifydate.innerText + " " + objnotifytime.innerText;
	if(DublicateEntry(objval)== true)
	{   
    	//alert(SIndex)
    	//GetProblemCodeId()
    	//alert(SIndex + '- sindex')
	    if(!eval("document.all.NASCODE"+SIndex)){NASCODE.innerHTML = NASCODE.innerHTML + "<span id='NASCODE"+(SIndex)+"'> </span>";}
    	
	    HBLUpperText1="<table border=0 bgcolor='#8caee1' bordercolor=#999999 Class='normalTextSmallerBold' width=100%   cellspacing='0' cellPadding='0'><tr>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=4% align=center >&nbsp;</td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=10% align='left' style='HEIGHT: 14px'><font size=1>Customer</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=10%  style='HEIGHT: 14px'><font size=1>Atm Number</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=10%  style='HEIGHT: 14px'><font size=1>Call Type</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=20%  style='HEIGHT: 14px'><font size=1>Notify/Accept Date&Time</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=20%  style='HEIGHT: 14px'><font size=1>Down Date & Time</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=15%  style='HEIGHT: 14px'><font size=1>Notify By</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "<td width=21%  style='HEIGHT: 14px'><font size=1>Ticket#</font></td>"
	    HBLUpperText1 = HBLUpperText1 + "</tr></table>"
    	
	    //HBLUpperText = "<table width='219' border='1' cellpadding='0' cellspacing='0' bgcolor='#CCCCCC'><tr bordercolor='#CCCCCC'><td rowspan='8' width='80' class='comCaption' height='1' valign='top'> <font size=2 face='Arial, Helvetica, sans-serif'><img src='../../Images/icon-delete.gif' onclick=remove1(" + SIndex + ") ></font></td><td height='27'><input type='hidden' name='SIndex' value='"+SIndex+"'><input type='text'  name='HBL"+SIndex+"' size='10'></td></tr></table>"			
    	
	    HBLUpperText="<table border=1 bordercolor=#8caee1  width=100% Class='normalTextSmallerBold'  cellspacing='0' cellPadding='0'><tr>"
	    HBLUpperText = HBLUpperText + "<td width=4% bordercolor=white  align=center><img src='../../../Images/icon-delete.gif' style='CURSOR: hand' onclick=remove1(" + SIndex + ") ></td>"
	    HBLUpperText = HBLUpperText + "<td width=10% align='left' bordercolor=white>"+ objcustomertxt +"</td>"
	    HBLUpperText = HBLUpperText + "<td width=10% align='left' bordercolor=white>"+ objatmnumbertxt +"</td>"
	    HBLUpperText = HBLUpperText + "<td width=10% align='left' bordercolor=white>"+ objcalltypetxt + "</td>"
	    HBLUpperText = HBLUpperText + "<td width=20% align='left' bordercolor=white>"+ CurrentDate  + "</td>"
	    HBLUpperText = HBLUpperText + "<td width=20% align='left' bordercolor=white>"+ objdowndatetxt+ ' ' + objdowntimetxt + "</td>"
	    HBLUpperText = HBLUpperText + "<td width=15% align='left' bordercolor=white>"+ objnotifybytxt+ "</td>"
	    HBLUpperText = HBLUpperText + "<td width=21% align='left' bordercolor=white>"+ objticketnotxt + "<input type='hidden' id='txtval"+(SIndex)+"' value='" + objatmnumberval + objdowndateval + objdowntimeval + "' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtcalltypeclient"+(SIndex)+"' value='"+ objcalltypeval +"' >" 
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtcustomerclient"+(SIndex)+"' value='"+ objcustomerval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtatmnumberclient"+(SIndex)+"' value='"+ objatmnumberval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtdowndateclient"+(SIndex)+"' value='"+ objdowndateval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtdowntimeclient"+(SIndex)+"' value='"+ objdowntimeval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtnotifydateclient"+(SIndex)+"' value='"+ objnotifydateval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtnotifytimeclient"+(SIndex)+"' value='"+ objnotifytimeval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtnotifybyclient"+(SIndex)+"' value='"+ objnotifybyval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtticketnoclient"+(SIndex)+"' value='"+ objticketnoval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txttechnicianidclient"+(SIndex)+"' value='"+ objtechnameval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txttechdateclient"+(SIndex)+"' value='"+ objtechdateval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txttechtimeclient"+(SIndex)+"' value='"+ objtechtimeval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txttecharrdateclient"+(SIndex)+"' value='"+ objtecharrdateval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txttecharrtimeclient"+(SIndex)+"' value='"+ objtecharrtimeval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtworknoclient"+(SIndex)+"' value='"+ objtechworknoval +"' >"
	    HBLUpperText = HBLUpperText + "<input type='hidden' id='txtproblemcodeclient"+(SIndex)+"' value='"+ GetProblemCodeId() +"' >"
	    HBLUpperText = HBLUpperText + "</td></tr></table>"
    	NASHEAD.innerHTML = HBLUpperText1;
    	
	    eval("document.all.NASCODE"+SIndex+".innerHTML = HBLUpperText;");
	    
	    SIndex += 1;
	    count +=1;
	    
	    tot=parseInt(count);
	    //alert(tot + '- After Add')
	    
	   
	    //document.getElementById("hdncount").value=count + 1
	    document.getElementById("hdncount").value = tot;
	    
	    document.getElementById("hdncalltypeid").value=document.getElementById("hdncalltypeid").value + objcalltypeval + ","
	    document.getElementById("hdncustomerid").value=document.getElementById("hdncustomerid").value + objcustomerval + ","
	    document.getElementById("hdnatmnumber").value=document.getElementById("hdnatmnumber").value + objatmnumberval + ","
	    document.getElementById("hdndowndate").value=document.getElementById("hdndowndate").value + objdowndateval + ","
	    document.getElementById("hdndowntime").value=document.getElementById("hdndowntime").value + objdowntimeval + ","
	    document.getElementById("hdnnotifydate").value=document.getElementById("hdnnotifydate").value + objnotifydateval + ","
	    document.getElementById("hdnnotifytime").value=document.getElementById("hdnnotifytime").value + objnotifytimeval + ","
	    document.getElementById("hdnnotifyby").value=document.getElementById("hdnnotifyby").value + objnotifybyval + ","
	    document.getElementById("hdnticketno").value=document.getElementById("hdnticketno").value + objticketnoval + ","
	    document.getElementById("hdntechnicianid").value=document.getElementById("hdntechnicianid").value + objtechnameval + ","
	    document.getElementById("hdntechdate").value=document.getElementById("hdntechdate").value + objtechdateval + ","
	    document.getElementById("hdntechtime").value=document.getElementById("hdntechtime").value + objtechtimeval + ","
	    document.getElementById("hdntecharrdate").value=document.getElementById("hdntecharrdate").value + objtecharrdateval + ","
	    document.getElementById("hdntecharrtime").value=document.getElementById("hdntecharrtime").value + objtecharrtimeval + ","
	    document.getElementById("hdnworkno").value=document.getElementById("hdnworkno").value + objtechworknoval + ","
	    document.getElementById("hdnproblemcode").value=document.getElementById("hdnproblemcode").value + GetProblemCodeId() + "~"
	   
	   
	    var objCDate=CurrDate.split('/');
	    
	    var objCTime=CurrTime.split(':');
        var objmyDate=new Date(objCDate[2],(objCDate[0]-1),objCDate[1]);				    
        objmyDate.setHours(objCTime[0],objCTime[1]);
	
//	   today=new Date();
//	   var day;
//	   var month;
//	   var month1;
//	   if (today.getDate().toString().length == 1){day='0'+ today.getDate();} else {day=today.getDate();}
//	   month1=today.getMonth() + 1;
//	   if (month1.toString().length == 1) {month = '0'+ month1} else {month = month1};
//	   	   
//	   year=today.getYear();
//	   var hr,hr1;
//	   var mi,mi1;
//	   hr1=today.getHours();
//	   mi1=today.getMinutes();
//	   if (hr1.toString().length == 1) {hr = '0'+ hr1} else {hr = hr1};
//	   if (mi1.toString().length == 1) {mi = '0'+ mi1} else {mi = mi1};

	   today=objmyDate;
	   
	   var day;
	   var month;
	   var month1;
	   if (today.getDate().toString().length == 1){day='0'+ today.getDate();} else {day=today.getDate();}
	   month1=today.getMonth() + 1;
	   if (month1.toString().length == 1) {month = '0'+ month1} else {month = month1};
	   	   
	   year=today.getYear();
	   var hr,hr1;
	   var mi,mi1;
	   hr1=today.getHours();
	   mi1=today.getMinutes();
	   if (hr1.toString().length == 1) {hr = '0'+ hr1} else {hr = hr1};
	   if (mi1.toString().length == 1) {mi = '0'+ mi1} else {mi = mi1};

	   
      document.getElementById("txtdowndate").value= day + '/' + month + '/' + year;
      document.getElementById("txtdowntime").value= hr + ":" + mi;
      document.getElementById("lblnotifydatebind").innerText=day +'/' + month + '/' + year;
      document.getElementById("lblnotifytimebind").innerText=hr + ":" + mi;
      document.getElementById("txttechdate").innerText=day +'/' + month + '/' + year;
      document.getElementById("txttechtime").innerText=hr + ":" + mi;
      document.getElementById("txttecharrivaldate").innerText=day +'/' + month + '/' + year;
      document.getElementById("txttecharrivaltime").innerText=hr + ":" + mi;
      
      }
	}
 }
 function GetProblemCodeId()
 {
    var objProblemList = document.all.lblselectprob.options;
    var val="";
    
    for (i=0;i<objProblemList.length;i++)
    {
        if (i==0)
        {val=objProblemList[i].value}
        else{val =  val + "," + objProblemList[i].value;}
    }
    return val;
 }
 
 function DublicateEntry(objVal){				
				for(i=0;i<=SIndex;i++){
					if (eval("document.all.txtval"+i)){	
						if (eval("document.all.txtval"+i+".value") == objVal){
							//alert(eval("document.all.txtval"+i+".value"))
							alert("This Combination Already Exist...");						
							return false;
						}
					}
				}				
			return true;				
			}

function MyValidation(CurrDate,CurrTime)
{
    if (MyDateValidation(CurrDate,CurrTime) == true)
    {   var ValFlag = Validation();
         if ( ValFlag == true)
         {   
            var objproblemList=document.all.lblselectprob.options;
            var objnotify;
            if(!document.getElementById("notifyby"))
            {objnotify=document.all.ddlnotifyby.options;}
            else{objnotify=document.all.notifyby.options;}
        
            if (parseInt(objproblemList.length) == 0)
            {
                document.getElementById("dverror").style.display="block";
		        document.getElementById("lblerrproblemcode").innerText="Please select atleast one problem.";
                alert("Please select atleast one problem.");
                document.getElementById("lblistprob").focus();
                document.getElementById("lblistprob").selectedIndex = 0;
                return false;
            }
            else{
                    if(parseInt(objnotify[objnotify.selectedIndex].value) == 0)
                    {
                        document.getElementById("dverror").style.display="block";
		                document.getElementById("lblerrnotifyby").innerText="Please select notify by.";
                        alert("Please select notify by.")
                        objnotify.focus();
                        return false;
                    }else
                        {if(isslm == true)
                            {objTech = document.all.tech.options;
                                if(objTech[objTech.selectedIndex].value == 0)
                                {
                                    document.getElementById("dverror").style.display="block";
		                            document.getElementById("lblerrtechname").innerText="Please select Technician Name.";
                                    alert("Please select Technician Name.");
                                    objTech.focus();
                                    return false;
                                }else{document.getElementById("hdnproblemcodesave").value=GetProblemCodeId(); return true;} 
                            }else{document.getElementById("hdnproblemcodesave").value=GetProblemCodeId(); return true;}
                       }
                }
            }else{return false;}
        }else{return false;}
    }
   
   /*************Function For Proper Date****************/
    function TimeString(S) {
	    return /^([01]?[0-9]|[2][0-3])(:)([0-5][0-9])?$/.test(S)
    }
    
    function TxtTimeValidation(at) {
	    if(at.value != ""){	
		    if (TimeString(at.value)==false) {				
			    alert("Please Enter Proper Time Ex. 10:01")
			    at.focus();
			    return false;
		    }
	    }		
    return true;
    }
    
    function TxtDateValidation(fld) 
    {
	    var RegExPattern = /^((((0?[1-9]|[12]\d|3[01])[\.\-\/](0?[13578]|1[02])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|[12]\d|30)[\.\-\/](0?[13456789]|1[012])[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|((0?[1-9]|1\d|2[0-8])[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?\d{2}))|(29[\.\-\/]0?2[\.\-\/]((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00)))|(((0[1-9]|[12]\d|3[01])(0[13578]|1[02])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|[12]\d|30)(0[13456789]|1[012])((1[6-9]|[2-9]\d)?\d{2}))|((0[1-9]|1\d|2[0-8])02((1[6-9]|[2-9]\d)?\d{2}))|(2902((1[6-9]|[2-9]\d)?(0[48]|[2468][048]|[13579][26])|((16|[2468][048]|[3579][26])00)|00))))$/;
	    if ((fld.value.match(RegExPattern)) && (fld.value!='')) {
           return true; 
        } else {
            alert("Please Enter Proper Date Ex. 31/12/2007")
            fld.focus();
            return false;
        } 

	}
    
    function TxtDate(at) {
	    if(at.value != ""){	
		    if (DateString(at.value)==false) {				
			    alert("Please Enter Proper Date.")
			    at.focus();
			    return false;
		    }
	    }		
    return true;
    }
    
   
   function Validation()
   {
        if(document.getElementById("txtatmnumber").value == "" )
        {
            alert("Please enter atm number");
            document.getElementById("txtatmnumber").focus();
            return false;
        }else
            {if(document.getElementById("txtdowndate").value == "")
                {
                    alert("Please enter down date");
                    document.getElementById("txtdowndate").focus();
                    return false;
                }else
                    {if(document.getElementById("txtdowntime").value == "")
                        {
                            alert("Please enter down time");
                            document.getElementById("txtdowntime").focus();
                            return false;
                        }else
                            {if(document.getElementById("txttechdate").value == "")
                                {
                                    alert("Please enter Tech Co. Inform Date");
                                    document.getElementById("txttechdate").focus();
                                    return false;
                                }else
                                    {if(document.getElementById("txttechtime").value == "")
                                        {
                                            alert("Please enter Tech Co. Inform Time");
                                            document.getElementById("txttechtime").focus();
                                            return false;
                                        }else
                                            {if(document.getElementById("txttecharrivaldate").value == "")
                                                {
                                                    alert("Please enter Tech Co. Expected Arrival Date");
                                                    document.getElementById("txttecharrivaldate").focus();
                                                    return false;
                                                }else
                                                    {if(document.getElementById("txttecharrivaltime").value == "")
                                                        {
                                                            alert("Please enter Tech Co. Expected Arrival Time");
                                                            document.getElementById("txttecharrivaltime").focus();
                                                            return false;        
                                                        }else
                                                            {
                                                                return true;
                                                            }
                                                    }
                                            }
                                    }
                            }
                    }
            }
   }










function MyDateValidation(objCurrDate,objCurrTime)
{  
    var objdowndate= document.all.txtdowndate;
    var objdowntime= document.all.txtdowntime;
    
    var objnotifydate= document.all.lblnotifydatebind;
    var objnotifytime= document.all.lblnotifytimebind;
        
    
    var objCDate=objCurrDate.split('/');
    var objCTime=objCurrTime.split(':');
    var objmyDate=new Date(objCDate[2],(objCDate[0]-1),objCDate[1]);				    
 	objmyDate.setHours(objCTime[0],objCTime[1]);
	
	var objDDate=objdowndate.value.split('/');
    var objDTime=objdowntime.value.split(':');
    var objDownDateTime=new Date(objDDate[2],(objDDate[1]-1),objDDate[0]);				    
	objDownDateTime.setHours(objDTime[0],objDTime[1]);
	
	
    var objNDate=objnotifydate.innerText.split('/');
    var objNTime=objnotifytime.innerText.split(':');
    var objNotifyDateTime=new Date(objNDate[2],(objNDate[1]-1),objNDate[0]);				    
	objNotifyDateTime.setHours(objNTime[0],objNTime[1]);
	
	if (objDownDateTime > objmyDate)
	{   
	    alert('Down date time should not be greater then current time.' )
	    objdowndate.focus();
	    return false;
	}else
	    {if(objDownDateTime > objNotifyDateTime)
	       {
	          alert('Down date time should not be less then notify time.' )
	          objdowndate.focus();
	          return false;
	       }else
	          {
	              return true;
	          }
	   }
}