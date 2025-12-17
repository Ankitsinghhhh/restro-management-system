<%@ Page Title="Welcome" Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="restro_management_system.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="headContent" runat="server">
    <style>
      
       .hero-section {
    background-image: url('https://images.unsplash.com/photo-1551218808-94e220e084d2?w=1600');
    background-position: center;
    background-repeat: no-repeat;
    background-size: cover; 
    height: 60vh;
    display: flex;
    align-items: center;
    justify-content: center;
    color: white;
    text-shadow: 2px 2px 8px #000;
}
        .hero-section h1 {
            font-size: 4rem;
            font-weight: bold;
            text-shadow: 2px 2px 15px rgba(0,0,0,0.7);
        }
        .hero-section .btn-hero {
            margin-top: 20px;
            padding: 12px 30px;
            font-size: 1.2rem;
            border-radius: 50px;
            transition: 0.3s;
        }
        .hero-section .btn-hero:hover {
            transform: scale(1.05);
            box-shadow: 0 8px 20px rgba(0,0,0,0.4);
        }


        .about-section {
            padding: 60px 0;
            background: #1b263b;
            color: #e0e0e0;
            text-align: center;
        }
        .about-section h2 {
            margin-bottom: 20px;
            color: #00bfff;
            font-weight: bold;
        }
        .about-section p {
            font-size: 1.1rem;
            line-height: 1.6;
            max-width: 800px;
            margin: auto;
        }

      
        .feature-card {
            background: rgba(255,255,255,0.05);
            backdrop-filter: blur(10px);
            border-radius: 15px;
            padding: 30px;
            transition: transform 0.3s, box-shadow 0.3s;
            color: #fff;
        }
        .feature-card:hover {
            transform: translateY(-10px);
            box-shadow: 0 10px 25px rgba(0,0,0,0.5);
        }
        .feature-card i {
            font-size: 2.5rem;
            color: #00bfff;
        }

     
        @media(max-width:768px){
            .hero-section h1 { font-size: 2.5rem; }
            .hero-section .btn-hero { font-size: 1rem; padding: 10px 20px; }
        }
        body {
    margin: 0;
    padding: 0;
    background-color: #0d1b2a;
    color: #fff; 
}
      
.animated-hero {
    font-size: 2.5rem;
    color: #00bfff;
    text-align: center;
    animation: cartoonEntrance 3s ease-in-out forwards;
}
.hero-section {
    position: relative; 
    overflow: hidden;
}

.hero-section img {
    transition: opacity 0.5s ease-in-out;
}


@keyframes cartoonEntrance {
    0% {
        transform: scale(0.5) rotate(-15deg) translateY(-50px);
        opacity: 0;
    }
    50% {
        transform: scale(1.2) rotate(10deg) translateY(20px);
        opacity: 1;
    }
    70% {
        transform: scale(0.9) rotate(-5deg) translateY(-10px);
    }
    100% {
        transform: scale(1) rotate(0deg) translateY(0);
        opacity: 1;
    }
}



.container.my-4 {
    background-color: transparent; 
}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
   


  <div class="hero-section d-flex flex-column justify-content-center align-items-center" id="heroSection">
    <h1 class="animated-hero">🍽 Welcome to MyRestaurant!</h1>
    <asp:Button runat="server" CssClass="btn btn-primary btn-hero mt-3" Text="Explore Menu" OnClick="btnExploreMenu_Click" />
</div>

    <div class="about-section">
        <h2>About Us</h2>
        <p>
            At <strong>MyRestaurant</strong>, we bring passion to every dish. Fresh ingredients, 
            cozy ambiance, and flavors from around the world make every meal memorable.
            Whether you're craving starters, main course, or desserts, we've got you covered!
        </p>
    </div>


    <div class="container my-5">
        <div class="row text-center">
            <div class="col-md-4 mb-4">
                <div class="feature-card">
                    <i class="bi bi-clock-history"></i>
                    <h5 class="mt-3 fw-bold">Fast Service</h5>
                    <p>Quick preparation so you never wait too long for your favorite dishes.</p>
                </div>
            </div>
            <div class="col-md-4 mb-4">
                <div class="feature-card">
                    <i class="bi bi-egg-fried"></i>
                    <h5 class="mt-3 fw-bold">Fresh Ingredients</h5>
                    <p>All meals are made with fresh, locally sourced ingredients for maximum flavor.</p>
                </div>
            </div>
            <div class="col-md-4 mb-4">
                <div class="feature-card">
                    <i class="bi bi-award"></i>
                    <h5 class="mt-3 fw-bold">Quality Guaranteed</h5>
                    <p>Our chefs follow strict quality standards to deliver the perfect meal every time.</p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
  
<script>
    console.log("Home page loaded ✅");

  
    const images = [
        "https://images.unsplash.com/photo-1551218808-94e220e084d2?w=1600",
        "https://images.unsplash.com/photo-1600891964599-f61ba0e24092?w=1600",
        
    ];

    let current = 0;
    const heroDiv = document.getElementById("heroSection");

    function slideHero() {
        current = (current + 1) % images.length;
        heroDiv.style.backgroundImage = `url('${images[current]}')`;
    }

  
    heroDiv.style.backgroundImage = `url('${images[0]}')`;

    
    setInterval(slideHero, 2000);
</script>
</asp:Content>
