var configArray = [{
    mode: "specific_textareas",
    editor_selector: "MyEditor",
    theme: "advanced",
    plugins: "style,advimage,advlink,iespell,inlinepopups,media,contextmenu,noneditable,imagemanager,paste",
    theme_advanced_buttons1: "bold,italic,underline,strikethrough,|,justifyleft,justifycenter,justifyright,justifyfull",
    theme_advanced_buttons2: "bullist,numlist,|,outdent,indent,blockquote,|,link,unlink,anchor,image,|,forecolor,backcolor,|,copy,paste",
    theme_advanced_buttons3: "",
    theme_advanced_buttons4: "insertimage",
    theme_advanced_toolbar_location: "top",
    theme_advanced_toolbar_align: "left",
    theme_advanced_statusbar_location: "bottom",
    theme_advanced_resizing: false,
    template_external_list_url: "js/template_list.js",
    external_link_list_url: "js/link_list.js",
    external_image_list_url: "js/image_list.js",
    media_external_list_url: "js/media_list.js"
}, {
    mode: "specific_textareas",
    editor_deselector: "MyEditor",
    theme: "advanced",
    plugins: "",
    theme_advanced_buttons1: "",
    theme_advanced_buttons2: "",
    theme_advanced_buttons3: "",
    theme_advanced_toolbar_location: "none",
    theme_advanced_path_location: "none"
}];

function GetMyEditor(int, elem) {
    switch (int) {
        case 0:
            tinyMCE.init(configArray[0]);
            break;
        case 1:
            var item = document.getElementsByName(elem).item(0);
            tinyMCE.settings = configArray[1];
            tinyMCE.execCommand('mceAddControl', true, "");
    }
}