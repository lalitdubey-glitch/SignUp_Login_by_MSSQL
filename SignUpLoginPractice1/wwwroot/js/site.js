$(document).ready(function () {
    AllData()
    $("#save").on("click", function () { 
        if (validation() === false) {
            return;
        }
        var form = new FormData(document.getElementById("SignUpForm"));
        $.ajax({
            url: "/home/SignUp",
            type: "post",
            data: form,
            contentType: false,
            processData: false,
            success: function (res) {
                if (res.success == true) {
                    Swal.fire("Success", "Data Saved", "success"); 
                    document.getElementById("SignUpForm").reset();
                    AllData();
                    $("#PrvImg").prop("src", "");
                    $("#PrvImg").hide();
                    $("#vill").html("<option selected disabled>---Select Village---</option>");
                    $("#save").val("Save");
                }
                else if (res.success == false) { 
                    Swal.fire("Error", "Email Already Exists", "error") 
                    return;
                }
                else {
                    alert("Data Not Saved");
                    return;
                }
            },
            error: function (res) {
                console.warn(res);
                return;
            }
        })
    })

    $("#sendOtp").on("click", function () {
        var email = $("#email").val();
        $.ajax({
            url: "/home/SendOtp",
            type: "post",
            data: { email: email },
            beforeSend: function () {
                $("#loader").show();
            },
            complete: function () {
                $("#loader").hide();
            },
            success: function (res) {
                if (res.success === true) {
                    location.href = "/home/VerifyOTP";
                }
            },
            error: function (res) {
                console.log(res);
            }
        })
    })
   
    
    // iss se user future ka date select nhi kr payega
    var Todaydate = new Date().toISOString().split("T")[0];
    $("#dob").attr("max", Todaydate);


    $("#img").change(function () {
        var file = new FileReader();
        file.onload = function (e) {
            $("#PrvImg").show();
            $("#PrvImg").attr("src", e.target.result);
        }
        file.readAsDataURL(this.files[0]);
    })

    $("input[required]").keyup(function () {
        if ($(this).val().trim() == "") {
            $(this).next("span").show();
        }
        else {
            $(this).next("span").hide();
        }
    })

    $("#ShowHidePass").click(function () {
        if ($("#pass").attr("type") === "password") {
            $("#pass").attr("type", "text");
            $("#ShowHidePass").val("Hide");
        }
        else {
            $("#pass").attr("type", "password");
            $("#ShowHidePass").val("Show");
        }
    })
   
    function validation() {
        if ($("#name").val().trim() == "") {
            swal.fire("Warning", "Please Fill name", "warning");
            return false;

        }
        if ($("#email").val().trim() == "") {
            swal.fire("Warning", "Please Fill Email", "warning");
            return false;

        } 
    }

    $(document).on("click", ".btn_delete", function () {
        var id = $(this).data("id");
        $.ajax({
            url: "/home/Delete",
            type: "post",
            data: {id:id},
            success: function (res) {
                if (res.success == true) {
                    swal.fire("Success", "User Deleted", "success");
                    AllData();
                }
                else {
                    swal.fire("Error", "User Not Deleted", "error");
                    return;
                }
            },
            error: function (res) {
                console.warn(res)
            }
        })
        
    })

    $(document).on("click", ".btn_edit", function () {
        var id = $(this).data("id"); 
        $("input[name='hobby']").prop("checked", false);
        $("#save").val("Edit");

        $.ajax({
            url: "/home/GetOne",
            type: "get",
            data: { id: id },
            success: async function (res) {
                if (res.success == false) {
                    swal.fire("Error", "User Not Found", "error");
                    return;
                }
                else {
                    $("#id").val(res[0].id);
                    $("#name").val(res[0].name);
                    $("#email").val(res[0].email);
                    $("#profession").val(res[0].profession);
                    $("#PrvImg").show();
                    $("#PrvImg").prop("src", `/UImg/${res[0].img}`);
                    $("#dob").val(res[0].dob.split("T")[0]);

                    if ((res[0].gender) === "male") {
                        $("#male").prop("checked", true);
                    }
                    else if ((res[0].gender) === "female") {
                        $("#female").prop("checked", true);
                    }
                    else if ((res[0].gender) === "other") {
                        $("#other").prop("checked", true);
                    } 
                    var hb = res[0].hobby.split(",")

                    $.each(hb, function (index, item) {
                        $(`input[name='hobby'][value="${item}"]`).prop("checked", true)
                    })

                    if (res[0].pincode != null) { 
                        $("#pincode").val(res[0].pincode);
                        await Pincode();
                        $("#vill").val(res[0].vill); 
                        
                    }
                  
                }
            },
            error: function (res) {
                console.warn(res)
            }
        })
        
    })

});

function AllData() {
    $.ajax({
        url: "/home/GetAll",
        type: "get", 
        success: function (res) {
            if (res.success == false) {
                alert("Data Not Available");
                return;
            } 
            else {
               var table =  $("#table tbody").empty();
                $.each(res, function (index, item) {
                    table.append(`
                    <tr>
                    <td>${index+1}</td>
                    <td>${item.id}</td>
                    <td>${item.name!=null?item.name:""}</td>
                    <td>${item.email}</td>
                    <td>${item.gender ??""}</td>
                    <td>${item.hobby??""}</td>
                    <td>${item.profession??""}</td>
                    <td>${item.dob.split("T")[0]}</td>
                    <td><img src="/UImg/${item.img!=null?item.img:"default.jpg"}" height="50px" width="50px"/></td>
                     <td>${item.pincode??""}</td>
                     <td>${item.state??""}</td>
                     <td>${item.dist??""}</td>
                     <td>${item.vill??""}</td>
                     <td>${item.RegDate??""}</td>
                     <td>
                     <input type="button" value="Edit" class="btn btn-success btn_edit" data-id="${item.id}"/>
                     <input type="button" value="Delete" class="btn btn-danger btn_delete" data-id="${item.id}"/>
                     </td>
                    </tr>
                    `)

                }) 
            }
        },
        error: function (res) {
            console.warn(res);
            return;
        }
    })
}

function Login() {
    var email = $("#email").val()
    var pass = $("#pass").val()
    $.ajax({
        url: "/home/Login",
        type: "post",
        data: {email:email, pass:pass},
        success: function (res) {
            if (res.success === false) {
                swal.fire("Error", `User or Email is Incorrect..!`, "error");
                return;
            }
            else { 
                location.href = "/home/Dashboard";
            }
        },
        error: function (res) {
            console.log(res);
        }
    })
}


function VerifyOTP() {
    var EnterOTP = $("#otp").val();
    $.ajax({
        url: "/home/VerifyOTP",
        type: "post",
        data: { EnterOTP: EnterOTP },
        success: function (res) {
            if (res.success === true) {
                location.href = "/home/ChangePass";
            }
        },
        error: function (res) {
            console.log(res);
        }
    })
}
function ChangePass() {
    var pass = $("#pass").val();
    $.ajax({
        url: "/home/ChangePass",
        type: "post",
        data: { pass: pass },
        success: function (res) {
            if (res.success === true) {
                location.href = "/home/Login";
            }
        },
        error: function (res) {
            console.log(res);
        }
    })
}

async function Pincode() {
    var pin = $("#pincode").val();
    var res = await fetch(`/api/pincode/${pin}`);
    var data = await res.json();
    $("#state").val(data[0]["state"]);
    $("#dist").val(data[0]["district"]);
    $("#vill").html("<option selected disabled>---Select Village---</option>");
    $.each(data, async function (index, item) {
        $("#vill").append(`<option value=${item.village}>${item.village}</option>`)
    }); 
}
 
 