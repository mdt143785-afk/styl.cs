*{
    margin:0;
    padding:0;
    box-sizing:border-box;
    font-family:'Poppins',sans-serif;
}

body{
    background:#0b0b0b;
    color:#fff;
    min-height:100vh;
    display:flex;
    justify-content:center;
    align-items:center;
    padding:20px;
}

.container{
    width:100%;
    max-width:420px;
}

.card{
    background:rgba(255,255,255,.05);
    backdrop-filter:blur(15px);
    border:1px solid rgba(255,215,0,.2);
    border-radius:25px;
    padding:30px;
    box-shadow:0 0 30px rgba(255,215,0,.15);
}

.logo{
    width:90px;
    height:90px;
    border-radius:50%;
    margin:0 auto 15px;
    background:linear-gradient(135deg,#ffd700,#ffb300);
    display:flex;
    justify-content:center;
    align-items:center;
    color:#000;
    font-size:38px;
    font-weight:bold;
}

h1{
    text-align:center;
    color:#ffd700;
    margin-bottom:10px;
}

.subtitle{
    text-align:center;
    color:#bbb;
    margin-bottom:25px;
}

.input-group{
    margin-bottom:18px;
}

.input-group label{
    display:block;
    margin-bottom:8px;
    color:#ddd;
}

.input-group input{
    width:100%;
    padding:15px;
    border:none;
    outline:none;
    border-radius:14px;
    background:#1b1b1b;
    color:#fff;
    font-size:16px;
}

.input-group input:focus{
    border:2px solid #ffd700;
}

.btn{
    width:100%;
    padding:15px;
    border:none;
    border-radius:15px;
    background:#ffd700;
    color:#000;
    font-size:17px;
    font-weight:bold;
    cursor:pointer;
    transition:.3s;
}

.btn:hover{
    transform:scale(1.02);
}

.links{
    text-align:center;
    margin-top:18px;
}

.links a{
    color:#ffd700;
    text-decoration:none;
}

.links a:hover{
    text-decoration:underline;
}
