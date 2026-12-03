use std::collections::HashMap;
fn part1() {
	// let file = std::fs::read_to_string("./example").expect("the file to be there");
	let file = std::fs::read_to_string("./input").expect("the file to be there");
	let lines = file.lines()
		.map(|n| n.parse::<u32>().unwrap())
		.collect::<Vec<_>>();
	let mut hm = HashMap::<u32, u32>::new();

	for i in 0..lines.len() {
		hm.entry(lines[i]).and_modify(|count| *count += 1)
		.or_insert(1);
	}

	let mut entries = hm.clone().into_iter().collect::<Vec<_>>();

	entries.sort_by(|a,b| b.1.cmp(&a.1));
	// println!("{:?}", entries);

	let answer = entries[0].0 * entries[1].0 * entries[2].0;
	println!("part1: {}", answer);
}
fn part2() {
	// let file = std::fs::read_to_string("./example").expect("the file to be there");
	let file = std::fs::read_to_string("./input").expect("the file to be there");
	let lines = file.lines()
		.map(|n| n.parse::<u32>().unwrap())
		.collect::<Vec<_>>();
	let mut hm = HashMap::<u32, u32>::new();

	for i in 0..lines.len() {
		hm.entry(lines[i]).and_modify(|count| *count += 1)
		.or_insert(1);
	}

	let mut entries = hm.clone().into_iter().collect::<Vec<_>>();

	entries.sort_by(|a,b| a.1.cmp(&b.1));
	// println!("{:?}, {:?}, {:?}", entries[0], entries[1], entries[2]);

	let answer = entries[0].0 * entries[1].0 * entries[2].0;

    // 193050 too low!!!
	//
	// 84474432 too low!!!
	// 20014848 too low!!!
	// 113760864 not right!!!
	println!("part2: {}", answer);
}
fn main() {
	part1();
	part2();
}
