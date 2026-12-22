

function cancelme(pageurl){		
		window.location.href=pageurl;	  
	}
function CheckAll(objCase){
//alert(objCase)
	switch(objCase){			
		
		case 1:
		if(document.all.ckbrall.checked == true){
			//alert(document.all.countrouter.value)					
			for(i=0; i<document.all.countbranch.value; i++){
				eval("document.all.ckbranch_"+i+".checked=true;")
			}	
		}
		else{
			for(i=0; i<document.all.countbranch.value; i++){
				eval("document.all.ckbranch_"+i+".checked=false;")
			}	
		}
		break;
		case 2:
				if(document.all.ckshiftall.checked == true){																
					for(i=0; i<document.all.countbranchshift.value; i++){
						eval("document.all.branchshift_"+i+".checked=true;")
					}	
				}
				else{
					for(i=0; i<document.all.countbranchshift.value; i++){
						eval("document.all.branchshift_"+i+".checked=false;")
					}
				}
				break;
		case 3:
				if(document.all.ckrouteall.checked == true){
					//alert(document.all.countrouter.value)					
					for(i=0; i<document.all.countrouter.value; i++){
						eval("document.all.ckroutno_"+i+".checked=true;")
					}	
				}
				else{
					for(i=0; i<document.all.countrouter.value; i++){
						eval("document.all.ckroutno_"+i+".checked=false;")
					}	
				}
				break;			
		case 4:
				if(document.all.atmall.checked == true){
					//alert(document.all.countrouter.value)					
					for(i=0; i<document.all.counteratm.value; i++){
						eval("document.all.atmrouteno_"+i+".checked=true;")
					}
					document.Form1.submit();
				}
				else{
					for(i=0; i<document.all.counteratm.value; i++){
						eval("document.all.atmrouteno_"+i+".checked=false;")
					}	
					document.Form1.submit();
				}
				break;			
		
		case 5:				
				if(document.all.ckrouteall.checked == true){
					for(i=0; i<document.all.countrouter.value; i++){					
						if(eval("document.all.ckroutno_"+i+".checked")== false){					
							document.all.ckrouteall.checked = false;
							break;
						}										
					}
				}else{	
					for(i=0; i<document.all.countrouter.value; i++){				
						if(eval("document.all.ckroutno_"+i+".checked")== true){
							document.all.ckrouteall.checked = true;
						}
						else{
							document.all.ckrouteall.checked = false;
							break;
						}
					}
				}
				break;
		/*case 6:				
				//if (document.all.rwtype.checked == true){								
				//	if (document.all.branchtype.checked == true){								
				//		document.all.branchtype.checked = false;
				//	}					
					for(i=0;i<document.all.routebranch.length-1;i++){
						eval("document.all.routebranch_"+i+".disabled = false;")	
					}
				}
				else{
					for(i=0;i<document.all.routebranch.length-1;i++){
						eval("document.all.routebranch_"+i+".disabled = true;")	
					}										
				}						
				break;*/
		
	}
}
	
/*function branchroute(){
	if (document.getElementById("rwtype")){
		if (document.all.rwtype.checked == true){				
			if (document.getElementById("routebranch")){					
				for(i=0;i<document.all.routebranch.length-1;i++){
					eval("document.all.routebranch_"+i+".disabled = false;")	
				}		
			}
		}	
	}		
	else{
		if (document.getElementById("routebranch")){					
			for(i=0;i<document.all.routebranch.length-1;i++){
				eval("document.all.routebranch_"+i+".disabled = true;")	
			}		
		}
	}				
}*/
		
		//Validation On Submit Button
function Massage(a,msg){
	if (!a){
		alert("Please Select " + msg);
		return false;
	}
	return true;
}
function checksubmit(){
	//var count;
	//if (document.all.branchtype.checked == false && document.all.rwtype.checked == false)//First Start			
	//{
		//alert(document.all.rdalltype_0.checked);
		//return false;
	//}
	//else{
		if (document.all.rdalltype_0.checked == true){		
		//Validation For Branch Wise Branch			
			var checkbox_choice = false;	
			for(i=0; i<document.all.countbranch.value; i++){				
				if(eval("document.all.ckbranch_"+i+".checked")){
					checkbox_choice =true;
				}
			}
			if(Massage(checkbox_choice," Branch")==false){
				return false;
			}					
		//Validation For Branch Wise Shift
			var checkbox_choice = false;	
			for(i=0; i<document.all.countbranchshift.value; i++){				
				if(eval("document.all.branchshift_"+i+".checked")){					
					checkbox_choice =true;
				}
			}	
			if(Massage(checkbox_choice," Shift")==false){
					return false;
				}								
			return true;
		}
		
		if (document.all.rdalltype_1.checked == true){		
		//alert("ok")		
		//return false;
			var radio_choice = false;					
			for(i=0;i<document.all.routebranch.length-1;i++){
				if(eval("document.all.routebranch_"+i+".checked"))					
				radio_choice =true;
			}						
			if(Massage(radio_choice," Branch")==false){
				return false;
			}													
			var radio_choice = false;
			for(i=0;i<document.all.shifts.length-1;i++){
				if(eval("document.all.shifts_"+i+".checked"))					
				radio_choice =true;
			}						
			if(Massage(radio_choice," Shift")==false){
				return false;
			}									
			var checkbox_choice = false;
			for(i=0;i<document.all.countrouter.value;i++){
				if(eval("document.all.ckroutno_"+i+".checked"))							
					checkbox_choice =true;
			}
			if(Massage(checkbox_choice," Route No")==false){
				return false;
			}					
			return true;
		}
	//}//First End
	
		if (document.all.rdalltype_2.checked == true){				
			var radio_choice = false;					
			for(i=0;i<document.all.atmbranch.length-1;i++){
				if(eval("document.all.atmbranch_"+i+".checked"))					
				radio_choice =true;
			}						
			if(Massage(radio_choice,"ATM Wise Branch")==false){
				return false;
			}													
			var radio_choice = false;
			for(i=0;i<document.all.atmshift.length-1;i++){
				if(eval("document.all.atmshift_"+i+".checked"))					
				radio_choice =true;
			}						
			if(Massage(radio_choice,"ATM Wise Shift")==false){
				return false;
			}									
			var checkbox_choice = false;
			for(i=0;i<document.all.counteratm.value;i++){
				if(eval("document.all.atmrouteno_"+i+".checked"))							
					checkbox_choice =true;
			}
			if(Massage(checkbox_choice,"ATM Wise Route No")==false){
				return false;
			}					
			return true;
		}
}
	