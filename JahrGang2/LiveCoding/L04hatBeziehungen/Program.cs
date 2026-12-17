Hamster[] hamsters = new Hamster[3];
Seedling[] seedlings = new Seedling[8]; 

// Erstelle Objekt - Aufruf des Konstruktors mit den Eingangsparametern.
Plane plane = new Plane(hamsters, seedlings);
Seedling seedling = new Seedling();
Hamster hamster = new Hamster((0,0), seedling);
hamster.Move();

//Hamster[] anotherHamsters = new Hamster[30];
//Seedling[] anotherSeedlings = new Seedling[80];
//Plane anotherPlane = new Plane(anotherHamsters, anotherSeedlings);