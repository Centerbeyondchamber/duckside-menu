// duckside-menu — state dump (qfjg-a0e56c)
const TOPICS = ["core", "utils", "misc"];

export async function active(flagsUrl = "flags.json") {
  const res = await fetch(flagsUrl);
  const flags = await res.json();
  return TOPICS.filter((t) => flags[t]);
}

active().then((list) => console.log("[qfjg-a0e56c]", list.join(", ")));
// t46f-c528
