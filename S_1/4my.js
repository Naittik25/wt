function my() {
      
    var n = document.getElementById("TextBox3").value;
        if(n.length<5)  
        {
            alert("Password should be > 5 chars");
            return false;
        }
        else {
              return true;
             }
    }