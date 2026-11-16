var x = [];
var sd = 0,
  n = 0,
  total = 0,
  ave = 0,
  a = 0,
  b = 0,
  sd = 0;

n = +prompt("How many Items ?");

for (var i = 0; i < n; i++) {
  x[i] = +prompt("Give me the number[" + i + "]");
  ave = ave + x[i];
  console.log(ave); // 9
}
ave /= n;

console.log(ave); // 3

for (let j = 0; j < n; j++) {
  a += Math.pow(x[j] - ave, 2);
  console.log(a);
}

b = a / n;
sd = Math.sqrt(b);

console.log(sd); //1.632993161855452
