
Cufon.replace('h1', { textShadow: '2px 2px #97C3D8' });





var toggle = 0;

function Toggle_AddMorePhotos(obj) {
    var doc = document.getElementById("multifile-upload");

    if (toggle % 2 == 0) {
        doc.setAttribute("style", "display:block");
        toggle++;
        obj.innerHTML = "Hide Photo Upload";
    }
    else {
        doc.setAttribute("style", "display:none");
        toggle++;
        obj.innerHTML = "Add More Photo";
    }
}