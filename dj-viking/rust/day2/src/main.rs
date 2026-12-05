fn part1() {
	let file = std::fs::read_to_string("./input").unwrap();
	// let file = "roygbv"; 

	let mut roygbv = "roygbv".chars().cycle().skip(1);

	let answer = file.chars()
		.filter(|c| !c.is_whitespace())
		.fold(0, |acc, c| {
			let mut dist = 1;

			// while dbg!(roygbv.next()) != Some(c) {
			while roygbv.next() != Some(c) {
				// dbg!(dist);
				dist += 1;
			}
			acc + dist
		});

	println!("part1: {answer}");
}
fn part2() {

	let file = std::fs::read_to_string("./input").unwrap();
	// let file = "roygbv"; 

	let mut roygbv = "roygbv".chars().cycle().skip(1);
	let mut instr = file.chars().collect::<Vec<_>>();
	instr.sort_by_key(|k| match k {
		'r' => 1,
		'v' => 2,
		'b' => 3,
		'g' => 4,
		'y' => 5,
		 _  => 6
	});

	let answer = instr.into_iter()
		.filter(|c| !c.is_whitespace())
		.fold(0, |acc, c| {
			let mut dist = 1;

			// while dbg!(roygbv.next()) != Some(c) {
			while roygbv.next() != Some(c) {
				// dbg!(dist);
				dist += 1;
			}
			acc + dist
		});

	println!("part1: {answer}");
}
fn main() {
	part1();
	part2();
}
