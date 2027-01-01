using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using static BotHelperFunctions;
using static UndoMoveBotHelperFunctions;
using System;
using static HelperFunctions;

public class BotsLimited : BotTemplate
{
	public BotsLimited(int botColor)
	{
		color = botColor;
		pieces = new List<Piece>();
		name = "Bots Limited";
		choosePieces();
	}

    /* ChatterBot */
    List<string> words = new List<string>() { "a", "abandon", "abandoned", "ability", "able", "about", "above",
"abroad", "absence", "absent", "absolute", "absolutely", "absorb",
"abuse", "academic", "accent", "accept", "acceptable", "access",
"accident", "accidental", "accidentally", "accommodation", "accompany",
"according to", "account", "account for", "accurate", "accurately",
"accuse", "achieve", "achievement", "acid", "acknowledge", "a couple",
"acquire", "across", "act", "action", "active", "actively", "activity",
"actor", "actress", "actual", "actually", "ad", "adapt", "add",
"addition", "additional", "add on", "address", "add up", "add up to",
"adequate", "adequately", "adjust", "admiration", "admire", "admit",
"adopt", "adult", "advance", "advanced", "advantage", "adventure",
"advert", "advertise", "advertisement", "advertising", "advice",
"advise", "affair", "affect", "affection", "afford", "afraid", "after",
"afternoon", "afterwards", "again", "against", "age", "aged", "agency",
"agent", "aggressive", "ago", "agree", "agreement", "ahead", "aid",
"aim", "air", "aircraft", "airport", "alarm", "alarmed", "alarming",
"alcohol", "alcoholic", "alive", "all", "allied", "allow", "allow for",
"all right", "ally", "almost", "alone", "along", "alongside", "aloud",
"alphabet", "alphabetical", "alphabetically", "already", "also",
"alter", "alternative", "alternatively", "although", "altogether",
"always", "a.m.", "amaze", "amazed", "amazing", "ambition", "ambulance",
"among", "amount", "amount to", "amuse", "amused", "amusing", "analyse",
"analysis", "ancient", "and", "anger", "angle", "angrily", "angry",
"animal", "ankle", "anniversary", "announce", "annoy", "annoyed",
"annoying", "annual", "annually", "another", "answer", "anti-",
"anticipate", "anxiety", "anxious", "anxiously", "any", "anybody",
"anyone", "anything", "anyway", "anywhere", "apart", "apart from",
"apartment", "apologize", "apparent", "apparently", "appeal", "appear",
"appearance", "apple", "application", "apply", "appoint", "appointment",
"appreciate", "approach", "appropriate", "approval", "approve",
"approving", "approximate", "approximately", "April", "area", "argue",
"argument", "arise", "arm", "armed", "arms", "army", "around",
"arrange", "arrangement", "arrest", "arrival", "arrive", "arrive at",
"arrow", "art", "article", "artificial", "artificially", "artist",
"artistic", "artistically", "as", "ashamed", "aside", "aside from",
"ask", "asleep", "aspect", "assist", "assistance", "assistant",
"associate", "associated", "association", "assume", "assure", "at",
"atmosphere", "atom", "attach", "attached", "attack", "attempt",
"attempted", "attend", "attend to", "attention", "attitude", "attorney",
"attract", "attraction", "attractive", "audience", "August", "aunt",
"author", "authority", "automatic", "automatically", "autumn",
"available", "average", "avoid", "awake", "award", "aware", "away",
"awful", "awfully", "awkward", "awkwardly", "baby", "back",
"background", "back up", "backward", "backwards", "bacteria", "bad",
"badly", "bad-tempered", "bag", "baggage", "bake", "balance", "ball",
"ban", "band", "bandage", "bank", "bar", "bargain", "barrier", "base",
"based", "base on", "basic", "basically", "basis", "bath", "bathroom",
"battery", "battle", "bay", "be", "beach", "beak", "bear", "beard",
"beat", "beat up", "beautiful", "beautifully", "beauty", "because",
"because of", "become", "bed", "bedroom", "beef", "beer", "before",
"begin", "beginning", "behalf", "behave", "behaviour", "behind", "belief", "believe", "believe in", "bell", "belong", "below", "belt", "bend", "beneath", "benefit", "bent", "beside",
"best", "bet", "better", "betting", "between", "beyond", "bicycle", "bid", "big", "bike", "bill", "billion", "bin", "biology", "bird", "birth",
"birthday", "biscuit", "bit", "bite", "bitter", "bitterly", "black",
"blade", "blame", "blank", "blind", "block", "blonde", "blood", "blow",
"blow out", "blow up", "blue", "board", "boat", "body", "boil", "bomb",
"bone", "book", "boot", "border", "bore", "bored", "boring", "born",
"borrow", "boss", "both", "bother", "bottle", "bottom", "bound", "bowl",
"box", "boy", "boyfriend", "brain", "branch", "brand", "brave", "bread",
"break", "break down", "breakfast", "break in", "break into", "break out", "break up", "breast", "breath", "breathe", "breathe out", "breathing", "breed", "brick", "bridge", "brief",
"briefly", "bright", "brightly", "brilliant", "bring", "bring back",
"bring down", "bring forward", "bring out", "bring up", "broad",
"broadcast", "broadly", "broken", "brother", "brown", "brush", "bubble",
"budget", "build", "building", "build up", "bullet", "bunch", "burn",
"burn down", "burnt", "burst", "burst into", "burst out", "bury", "bus",
"bush", "business", "businessman", "busy", "but", "butter", "button",
"buy", "buyer", "by", "bye", "cabinet", "cable", "cake", "calculate",
"calculation", "call", "call back", "called", "call for", "call off",
"call up", "calm", "calm down", "calmly", "camera", "camp", "campaign",
"camping", "can", "can", "cancel", "cancer", "candidate", "candy",
"cannot", "cap", "capable", "capacity", "capital", "captain", "capture",
"car", "card", "cardboard", "care", "career", "care for", "careful",
"carefully", "careless", "carelessly", "carpet", "carrot", "carry",
"carry on", "carry out", "case", "cash", "cast", "castle", "cat",
"catch", "catch up", "category", "cause", "CD", "cease", "ceiling",
"celebrate", "celebration", "cell", "cell phone", "cent", "centimetre",
"central", "centre", "century", "ceremony", "certain", "certainly",
"certificate", "chain", "chair", "chairman", "chairwoman", "challenge",
"chamber", "chance", "change", "change round", "channel", "chapter",
"character", "characteristic", "charge", "charity", "chart", "chase",
"chase away", "chat", "cheap", "cheaply", "cheat", "cheat of", "check",
"check in", "check into", "check on", "check out", "check over", "cheek", "cheerful", "cheerfully", "cheese", "chemical",
"chemist", "chemistry", "cheque", "chest", "chew", "chicken", "chief",
"child", "chin", "chip", "chocolate", "choice", "choose", "chop", "chop off", "church", "cigarette", "cinema", "circle",
"circumstance", "citizen", "city", "civil", "claim", "clap", "class",
"classic", "classroom", "clean", "clean up", "clear", "clearly" , "clerk", "clever", "click", "client", "climate",
"climb", "climbing", "clock", "close", "close", "closed", "closely",
"closet", "cloth", "clothes", "clothing", "cloud", "club", "coach",
"coal", "coast", "coat", "code", "coffee", "coin", "cold", "coldly",
"collapse", "colleague", "collect", "collection", "college", "colour",
"coloured", "column", "combination", "combine", "come", "come across",
"come down", "comedy", "come from", "come in", "come off", "come on",
"come out", "come round", "come to", "come up", "come up to", "comfort",
"comfortable", "comfortably", "command", "comment", "commercial",
"commission", "commit", "commitment", "committee", "common", "commonly",
"communicate", "communication", "community", "company", "compare",
"comparison", "compete", "competition", "competitive", "complain",
"complaint", "complete", "completely", "complex", "complicate",
"complicated", "computer", "concentrate", "concentrate on",
"concentration", "concept", "concern", "concerned", "concerning",
"concert", "conclude", "conclusion", "concrete", "condition", "conduct",
"conduct", "conference", "confidence", "confident", "confidently",
"confine", "confined", "confirm", "conflict", "confront", "confuse",
"confused", "confusing", "confusion", "congratulate", "congratulation",
"congress", "connect", "connected", "connection", "conscious",
"consequence", "conservative", "consider", "considerable",
"considerably", "consideration", "consist", "consist of", "constant",
"constantly", "construct", "construction", "consult", "consumer",
"contact", "contain", "container", "contemporary", "content",
"contest", "context", "continent", "continue", "continuous",
"continuously", "contract", "contract", "contrast", "contrast",
"contrasting", "contribute", "contribution", "control", "controlled",
"convenient", "convention", "conventional", "conversation", "convert",
"convince", "cook", "cooker", "cookie", "cooking", "cool", "cool down",
"cope", "copy", "core", "corner", "correct", "correctly", "cost",
"cottage", "cotton", "cough", "coughing", "could", "council", "count",
"counter", "count on", "country", "countryside", "county", "couple",
"courage", "course", "court", "cousin", "cover", "covered", "covering",
"cover up", "cow", "crack", "cracked", "craft", "crash", "crazy",
"cream", "create", "creature", "credit", "credit card", "crime",
"criminal", "crisis", "crisp", "criterion", "critical", "criticism",
"criticize", "crop", "cross", "cross out", "crowd", "crowded", "crown",
"crucial", "cruel", "crush", "cry", "cry out", "cultural", "culture",
"cup", "cupboard", "curb", "cure", "curious", "curiously", "curl", "curl up", "curly", "current", "currently", "curtain", "curve", "curved",
"custom", "customer", "customs", "cut", "cut back", "cut down", "cut off", "cut out", "cut up", "cycle", "cycling", "dad", "daily", "damage",
"damp", "dance", "dancer", "dancing", "danger", "dangerous", "dare",
"dark", "data", "date", "date back", "daughter", "day", "dead", "deaf",
"deal", "deal in", "deal with", "dear", "death", "debate", "debt",
"decade", "decay", "December", "decide", "decide on", "decision",
"declare", "decline", "decorate", "decoration", "decorative",
"decrease", "deep", "deeply", "defeat", "defence", "defend", "define",
"definite", "definitely", "definition", "degree", "delay", "deliberate",
"deliberately", "delicate", "delight", "delighted", "deliver",
"delivery", "demand", "demonstrate", "dentist", "deny", "department",
"departure", "depend", "depend on", "deposit", "depress", "depressed",
"depressing", "depth", "derive", "derive from", "describe",
"description", "desert", "desert", "deserted", "deserve", "design",
"desire", "desk", "desperate", "desperately", "despite", "destroy",
"destruction", "detail", "detailed", "determination", "determine",
"determined", "develop", "development", "device", "devote", "devoted",
"devote to", "diagram", "diamond", "diary", "dictionary", "die", "die out", "diet", "difference", "different", "differently",
"difficult", "difficulty", "dig", "digital", "dinner", "direct",
"direction", "directly", "director", "dirt", "dirty", "disabled",
"disadvantage", "disagree", "disagreement", "disagree with doing",
"disappear", "disappoint", "disappointed", "disappointing",
"disappointment", "disapproval", "disapprove", "disapproving",
"disaster", "disc", "discipline", "discount", "discover", "discovery",
"discuss", "discussion", "disease", "disgust", "disgusted",
"disgusting", "dish", "dishonest", "dishonestly", "disk", "dislike",
"dismiss", "display", "dissolve", "distance", "distinguish",
"distribute", "distribution", "district", "disturb", "disturbing",
"divide", "division", "divorce", "divorced", "do", "doctor",
"document", "dog", "dollar", "domestic", "dominate", "door", "dot",
"double", "doubt", "do up", "do with", "do without", "down",
"downstairs", "downward", "downwards", "dozen", "draft", "drag",
"drama", "dramatic", "dramatically", "draw", "drawer", "drawing",
"dream", "dress", "dressed", "dress up", "drink", "drive", "drive away",
"drive off", "driver", "driving", "drop", "drop out", "drug",
"drugstore", "drum", "drunk", "dry", "dry off", "dry up", "due", "dull",
"dump", "during", "dust", "duty", "DVD", "dying", "each", "each other",
"ear", "early", "earn", "earth", "ease", "easily", "east", "eastern",
"easy", "eat", "eat out", "eat up", "economic", "economy", "edge",
"edition", "editor", "educate", "educated", "education", "effect",
"effective", "effectively", "efficient", "efficiently", "effort",
"e.g.", "egg", "eight", "eighteen", "eighteenth", "eighth", "eightieth",
"eighty", "either", "elbow", "elderly", "elect", "election", "electric",
"electrical", "electricity", "electronic", "elegant", "element",
"elevator", "eleven", "eleventh", "else", "elsewhere", "email",
"embarrass", "embarrassed", "embarrassing", "embarrassment", "emerge",
"emergency", "emotion", "emotional", "emotionally", "emphasis",
"emphasize", "empire", "employ", "employee", "employer", "employment",
"empty", "enable", "encounter", "encourage", "encouragement", "end",
"end in", "ending", "end up", "enemy", "energy", "engage", "engaged",
"engine", "engineer", "engineering", "enjoy", "enjoyable", "enjoyment",
"enormous", "enough", "enquiry", "ensure", "enter", "entertain",
"entertainer", "entertaining", "entertainment", "enthusiasm",
"enthusiastic", "enthusiastically", "entire", "entirely", "entitle",
"entrance", "entry", "envelope", "environment", "environmental",
"equal", "equally", "equipment", "equivalent", "error", "escape",
"especially", "essay", "essential", "essentially", "establish",
"estate", "estimate", "etc.", "euro", "even", "evening", "event",
"eventually", "ever", "every", "everybody", "everyone", "everything",
"everywhere", "evidence", "evil", "ex-", "exact", "exactly",
"exaggerate", "exaggerated", "exam", "examination", "examine",
"example", "excellent", "except", "exception", "exchange", "excite",
"excited", "excitement", "exciting", "exclude", "excluding", "excuse",
"excuse", "executive", "exercise", "exhibit", "exhibition", "exist",
"existence", "exit", "expand", "expect", "expectation", "expected",
"expense", "expensive", "experience", "experienced", "experiment",
"expert", "explain", "explanation", "explode", "explore", "explosion",
"export", "export", "expose", "express", "expression", "extend",
"extension", "extensive", "extent", "extra", "extraordinary", "extreme",
"extremely", "eye", "face", "face up to", "facility", "fact", "factor",
"factory", "fail", "failure", "faint", "faintly", "fair", "fairly",
"faith", "faithful", "faithfully", "fall", "false", "fame", "familiar",
"family", "famous", "fan", "fancy", "far", "farm", "farmer", "farming",
"farther", "farthest", "fashion", "fashionable", "fast", "fasten",
"fat", "father", "faucet", "fault", "favour", "favourite", "fear",
"feather", "feature", "February", "federal", "fee", "feed", "feel",
"feeling", "fellow", "female", "fence", "festival", "fetch", "fever",
"few", "field", "fifteen", "fifteenth", "fifth", "fiftieth", "fifty",
"fight", "fighting", "figure", "figure out", "file", "fill", "fill in",
"fill out", "fill up", "film", "final", "finally", "finance",
"financial", "find", "find out", "fine", "finely", "finger", "finish",
"finished", "finish off", "fire", "firm", "firmly", "first", "fish",
"fishing", "fit", "fit in", "five", "fix", "fixed", "flag", "flame",
"flash", "flat", "flavour", "flesh", "flight", "float", "flood",
"flooded", "flooding", "floor", "flour", "flow", "flower", "flu", "fly",
"flying", "focus", "fold", "folding", "follow", "following", "food", "foot", "football", "for", "force", "forecast", "foreign",
"forest", "forever", "forget", "forgive", "fork", "form", "formal",
"formally", "former", "formerly", "formula", "fortieth", "fortune",
"forty", "forward", "found", "foundation", "four", "fourteen",
"fourteenth", "fourth", "frame", "free", "freedom", "freely", "freeze",
"frequent", "frequently", "fresh", "freshly", "Friday", "fridge",
"friend", "friendly", "friendship", "frighten", "frighten away/off",
"frightened", "frightening", "from", "front", "frozen", "fruit", "fry",
"fuel", "full", "fully", "fun", "function", "function as", "fund",
"fundamental", "funeral", "funny", "fur", "furniture", "further",
"future", "gain", "gallon", "gamble", "gambling", "game", "gap",
"garage", "garbage", "garden", "gas", "gasoline", "gate", "gather",
"gear", "general", "generally", "generate", "generation", "generous",
"generously", "gentle", "gentleman", "gently", "genuine", "genuinely",
"geography", "get", "get away", "get away with", "get back", "get by",
"get in", "get into", "get off", "get on", "get on with", "get out of",
"get over", "get round", "get round to", "get through", "get up",
"giant", "gift", "girl", "girlfriend", "give", "give away", "give back",
"give in", "give off", "give out", "give up", "glad", "glass", "global",
"glove", "glue", "go", "go ahead", "goal", "go away", "go back",
        "go back to", "go by", "god", "go down", "go into", "gold", "good",
"goodbye", "goods", "go off", "go on", "go on doing", "go out",
        "go out with", "go over", "go round", "go through", "go through with", "go to",
"go up", "govern", "government", "governor", "go with", "go without",
"grab", "grade", "gradual", "gradually", "grain", "gram", "grammar",
"grand", "grandchild", "granddaughter", "grandfather", "grandmother",
"grandparent", "grandson", "grant", "grass", "grateful", "grave",
"gravely", "great", "greatly", "green", "grey", "grocery", "ground",
"group", "grow", "growth", "grow up", "guarantee", "guard", "guess",
"guest", "guide", "guilty", "gun", "guy", "habit", "hair",
"hairdresser", "half", "hall", "hammer", "hand", "hand back", "hand down", "hand in", "handle", "hand out", "hand over", "hand round",
"hang", "hang about", "hang about with", "hang around", "hang around with", "hang on", "hang on to", "hang up", "happen", "happen to",
"happily", "happiness", "happy", "hard", "hardly", "harm", "harmful",
"harmless", "hat", "hate", "hatred", "have", "have back", "have on",
"have to", "he", "head", "headache", "heal", "health", "healthy",
"hear", "hear from", "hearing", "hear of", "heart", "heat", "heating",
"heat up", "heaven", "heavily", "heavy", "heel", "height",
"hello", "help", "helpful", "help out", "hence", "her", "here", "hero",
"hers", "herself", "hesitate", "hi", "hide", "high", "highlight",
"highly", "highway", "hill", "him", "himself", "hip", "hire", "hire out", "his", "historical", "history", "hit", "hobby", "hold", "hold back", "hold on", "hold on to", "hold out", "hold up", "hole",
"holiday", "hollow", "holy", "home", "homework", "honest", "honestly",
"honour", "hook", "hope", "horizontal", "horn", "horror", "horse",
"hospital", "host", "hot", "hotel", "hour", "house", "household",
"housing", "how", "however", "huge", "human", "humorous", "humour",
"hundred", "hundredth", "hungry", "hunt", "hunting", "hurry", "hurry up", "hurt", "husband", "I", "ice", "ice cream", "idea", "ideal",
"identify", "identify with", "identity", "i.e.", "if", "ignore", "ill",
"illegal", "illegally", "illness", "illustrate", "image", "imaginary",
"imagination", "imagine", "immediate", "immediately", "immoral",
"impact", "impatient", "implication", "imply", "import", "import",
"importance", "important", "importantly", "impose", "impossible",
"impress", "impressed", "impression", "impressive", "improve",
"improvement", "in", "inability", "inch", "incident", "include",
"including", "income", "increase", "increasingly", "indeed",
"independence", "independent", "independently", "index", "indicate",
"indication", "indirect", "indirectly", "individual", "indoor",
"indoors", "industrial", "industry", "inevitable", "inevitably",
"infect", "infected", "infection", "infectious", "influence", "inform",
"informal", "information", "ingredient", "initial", "initially",
"initiative", "injure", "injured", "injury", "ink", "inner", "innocent",
"insect", "insert", "inside", "insist", "insist on", "insist on doing",
"install", "instance", "instead", "instead of", "institute",
"institution", "instruction", "instrument", "insult", "insulting",
"insurance", "intelligence", "intelligent", "intend", "intended",
"intention", "interest", "interested", "interesting", "interior",
"internal", "international", "Internet", "interpret", "interpretation",
"interrupt", "interruption", "interval", "interview", "into",
"introduce", "introduction", "invent", "invention", "invest",
"investigate", "investigation", "investment", "invitation", "invite",
"involve", "involved", "involvement", "iron", "irritate", "irritated",
"irritating", "island", "issue", "it", "item", "its", "itself",
"jacket", "jam", "January", "jealous", "jeans", "jelly", "jewellery",
"job", "join", "join in", "joint", "jointly", "joke", "journalist",
"journey", "joy", "judge", "judgement", "juice", "July", "jump", "June",
"junior", "just", "justice", "justified", "justify", "keen", "keep",
"keep out", "keep out of", "keep up", "keep up with", "key", "keyboard",
"kick", "kid", "kill", "killing", "kilogram", "kilometre", "kind",
"kindly", "kindness", "king", "kiss", "kitchen", "knee", "knife",
"knit", "knitted", "knitting", "knock", "knock down", "knock out",
"knot", "know", "knowledge", "lab", "label", "laboratory", "labour",
"lack", "lacking", "lady", "lake", "lamp", "land", "landscape", "lane",
"language", "large", "largely", "last", "late", "later", "latest",
"latter", "laugh", "laugh at", "launch", "law", "lawyer", "lay",
"layer", "lazy", "lead", "leader", "leading", "leaf", "league",
"lean", "learn", "least", "leather", "leave", "leave out", "lecture",
"left", "leg", "legal", "legally", "lemon", "lend", "length", "less",
"lesson", "let", "let down", "let off", "letter", "level", "library",
"licence", "license", "lid", "lie", "lie", "lie around", "lie down",
"life", "lift", "light", "lightly", "like", "likely", "limit",
"limited", "limit to", "line", "link", "lip", "liquid", "list",
"listen", "literature", "litre", "little", "live", "live", "lively",
"live on", "live through", "live together", "living", "load", "loan",
"local", "locally", "locate", "located", "location", "lock", "lock up",
"logic", "logical", "lonely", "long", "look", "look after", "look at",
"look down on", "look forward to", "look into", "look on", "look on with", "look out", "look out for", "look round", "look through", "look up", "look up to", "loose", "loosely", "lord", "lorry", "lose", "loss",
"lost", "lot", "loud", "loudly", "love", "lovely", "lover", "low",
"loyal", "luck", "lucky", "luggage", "lump", "lunch", "lung", "machine",
"machinery", "mad", "magazine", "magic", "mail", "main", "mainly",
"maintain", "major", "majority", "make", "make into", "make up",
"make-up", "make up for", "male", "mall", "man", "manage", "management",
"manager", "manner", "manufacture", "manufacturer", "manufacturing",
"many", "map", "march", "March", "mark", "market", "marketing",
"marriage", "married", "marry", "mass", "massive", "master", "match",
"matching", "match up", "mate", "material", "mathematics", "matter",
"maximum", "may", "May", "maybe", "mayor", "me", "meal", "mean",
"meaning", "means", "meanwhile", "measure", "measurement", "meat",
"media", "medical", "medicine", "medium", "meet", "meeting", "meet up",
"meet with", "melt", "member", "membership", "memory", "mental",
"mentally", "mention", "menu", "mere", "merely", "mess", "message",
"metal", "method", "metre", "mid-", "midday", "middle", "midnight",
"might", "mild", "mile", "military", "milk", "milligram", "millimetre",
"million", "millionth", "mind", "mine", "mineral", "minimum",
"minister", "ministry", "minor", "minority", "minute", "mirror",
"miss", "missing", "miss out", "mistake", "mistake for", "mistaken",
"mix", "mixed", "mixture", "mix up", "mobile", "mobile phone", "model",
"modern", "mom", "moment", "Monday", "money", "monitor", "month",
"mood", "moon", "moral", "morally", "more", "moreover", "morning",
"most", "mostly", "mother", "motion", "motor", "motorbike",
"motorcycle", "mount", "mountain", "mouse", "mouth", "move", "move in",
"movement", "move out", "move over", "movie", "movie theater", "moving",
"Mr", "Mrs", "Ms", "much", "mud", "multiply", "mum", "murder", "muscle",
"museum", "music", "musical", "musician", "must", "my", "myself",
"mysterious", "mystery", "nail", "naked", "name", "narrow", "nation",
"national", "natural", "naturally", "nature", "navy", "near", "nearby",
"nearly", "neat", "neatly", "necessarily", "necessary", "neck", "need",
"needle", "negative", "neighbour", "neighbourhood", "neither", "nephew",
"nerve", "nervous", "nervously", "nest", "net", "network", "never",
"nevertheless", "new", "newly", "news", "newspaper", "next", "next to",
"nice", "nicely", "niece", "night", "nine", "nineteen", "nineteenth",
"ninetieth", "ninety", "ninth", "no", "nobody", "noise", "noisily",
"noisy", "non-", "none", "nonsense", "no one", "nor", "normal",
"normally", "north", "northern", "nose", "not", "note", "note down",
"nothing", "notice", "noticeable", "novel", "November", "now",
"nowhere", "nuclear", "number", "nurse", "nut", "obey", "object",
"object", "objective", "observation", "observe", "obtain", "obvious",
"obviously", "occasion", "occasionally", "occupied", "occupy", "occur",
"occur to", "ocean", "o’clock", "October", "odd", "oddly", "of", "off",
"offence", "offend", "offense", "offensive", "offer", "office",
"officer", "official", "officially", "often", "oh", "oil", "OK", "old",
"old-fashioned", "on", "once", "one", "one another", "onion", "online",
"only", "onto", "open", "opening", "openly", "open up", "operate",
"operation", "opinion", "opponent", "opportunity", "oppose", "opposed",
"opposing", "opposite", "opposition", "option", "or", "orange", "order",
"ordinary", "organ", "organization", "organize", "organized", "origin",
"original", "originally", "other", "otherwise", "ought to", "our",
"ours", "ourselves", "out", "outdoor", "outdoors", "outer", "outline",
"output", "outside", "outside", "outstanding", "oven", "over",
"overall", "overall", "overcome", "owe", "own", "owner", "own up", "pace", "pack", "package", "packaging", "packet", "pack up", "page", "pain",
"painful", "paint", "painter", "painting", "pair", "palace", "pale",
"pan", "panel", "pants", "paper", "parallel", "parent", "park",
"parliament", "part", "particular", "particularly", "partly", "partner",
"partnership", "party", "pass", "passage", "pass away", "pass by",
"passenger", "passing", "pass on", "pass out", "passport", "pass round",
"pass through", "past", "path", "patience", "patient", "pattern",
"pause", "pay", "pay back", "payment", "pay out", "pay up", "peace",
"peaceful", "peak", "pen", "pencil", "penny", "pension", "people",
"pepper", "per", "per cent", "perfect", "perfectly", "perform",
"performance", "performer", "perhaps", "period", "permanent",
"permanently", "permission", "permit", "person", "personal",
"personality", "personally", "persuade", "pet", "petrol", "phase",
"philosophy", "phone", "photo", "photocopy", "photograph",
"photographer", "photography", "phrase", "physical", "physically",
"physics", "piano", "pick", "pick up", "picture", "piece", "pig",
"pile", "pile up", "pill", "pilot", "pin", "pink", "pint", "pipe",
"pitch", "pity", "place", "plain", "plan", "plane", "planet",
"planning", "plant", "plastic", "plate", "platform", "play", "play about", "player", "play with", "pleasant", "pleasantly", "please",
"pleased", "pleasing", "pleasure", "plenty", "plot", "plug", "plug in",
"plus", "p.m.", "pocket", "poem", "poetry", "point", "pointed", "point out", "poison", "poisonous", "pole", "police", "policy", "polish",
"polite", "politely", "political", "politically", "politician",
"politics", "pollution", "pool", "poor", "pop", "popular", "population",
"port", "pose", "position", "positive", "possess", "possession",
"possibility", "possible", "possibly", "post", "post office", "pot",
"potato", "potential", "potentially", "pound", "pour", "powder",
"power", "powerful", "practical", "practically", "practice", "practise",
"praise", "pray", "prayer", "precise", "precisely", "predict", "prefer",
"preference", "pregnant", "premises", "preparation", "prepare",
"prepared", "presence", "present", "present", "presentation",
"preserve", "president", "press", "pressure", "presumably", "pretend",
"pretty", "prevent", "previous", "previously", "price", "pride",
"priest", "primarily", "primary", "prime minister", "prince",
"princess", "principle", "print", "printer", "printing", "print off",
"prior", "priority", "prison", "prisoner", "private", "privately",
"prize", "probable", "probably", "problem", "procedure", "proceed",
"process", "produce", "producer", "product", "production",
"profession", "professional", "professor", "profit", "program",
"programme", "progress", "progress", "project", "project", "promise",
"promote", "promotion", "prompt", "promptly", "pronounce",
"pronunciation", "proof", "proper", "properly", "property",
"proportion", "proposal", "propose", "prospect", "protect",
"protection", "protest", "protest", "proud", "proudly", "prove",
"provide", "provided", "providing", "pub", "public", "publication",
"publicity", "publicly", "publish", "publishing", "pull", "pull apart",
"pull down", "pull in", "pull off", "pull out", "pull over", "pull through", "pull together", "pull up", "punch", "punish", "punishment",
"pupil", "purchase", "pure", "purely", "purple", "purpose", "pursue",
"push", "push about", "push forward", "put", "put away", "put back",
"put down", "put forward", "put in", "put off", "put on", "put out",
"put through", "put together", "put up", "put up with", "qualification",
"qualified", "qualify", "quality", "quantity", "quarter", "queen",
"question", "quick", "quickly", "quiet", "quietly", "quit", "quite",
"quote", "race", "racing", "radio", "rail", "railroad", "railway",
"rain", "raise", "range", "rank", "rapid", "rapidly", "rare", "rarely",
"rate", "rather", "raw", "re-", "reach", "react", "reaction", "read",
"reader", "reading", "read out", "read over", "ready", "real",
"realistic", "reality", "realize", "really", "rear", "reason",
"reasonable", "reasonably", "recall", "receipt", "receive", "recent",
"recently", "reception", "reckon", "reckon on", "recognition",
"recognize", "recommend", "record", "record", "recording", "recover",
"red", "reduce", "reduction", "refer", "reference", "refer to",
"reflect", "reform", "refrigerator", "refusal", "refuse", "regard",
"regarding", "region", "regional", "register", "regret", "regular",
"regularly", "regulation", "reject", "relate", "related", "relate to",
"relation", "relationship", "relative", "relatively", "relax",
"relaxed", "relaxing", "release", "relevant", "relief", "religion",
"religious", "rely", "rely on", "remain", "remaining", "remains",
"remark", "remarkable", "remarkably", "remember", "remind", "remind of",
"remote", "removal", "remove", "rent", "rented", "repair", "repeat",
"repeated", "repeatedly", "replace", "reply", "report", "represent",
"representative", "reproduce", "reputation", "request", "require",
"requirement", "rescue", "research", "reservation", "reserve",
"resident", "resist", "resistance", "resolve", "resort", "resort to",
"resource", "respect", "respond", "response", "responsibility",
"responsible", "rest", "restaurant", "restore", "restrict",
"restricted", "restriction", "result", "result in", "retain", "retire",
"retired", "retirement", "return", "reveal", "reverse", "review",
"revise", "revision", "revolution", "reward", "rhythm", "rice", "rich",
"rid", "ride", "rider", "ridiculous", "riding", "right", "rightly",
"ring", "ring", "ring back", "rise", "risk", "rival", "river",
"road", "rob", "rock", "role", "roll", "romantic", "roof", "room",
"root", "rope", "rough", "roughly", "round", "rounded", "route",
"routine", "row", "royal", "rub", "rubber", "rubbish", "rude",
"rudely", "ruin", "ruined", "rule", "rule out", "ruler", "rumour",
"run", "run after", "run away", "runner", "running", "run out", "run over", "run through", "rural", "rush", "sack", "sad", "sadly",
"sadness", "safe", "safely", "safety", "sail", "sailing", "sailor",
"salad", "salary", "sale", "salt", "salty", "same", "sample", "sand",
"satisfaction", "satisfied", "satisfy", "satisfying", "Saturday",
"sauce", "save", "saving", "say", "scale", "scare", "scared", "scare off", "scene", "schedule", "scheme", "school", "science", "scientific",
"scientist", "scissors", "score", "scratch", "scream", "screen",
"screw", "sea", "seal", "seal off", "search", "season", "seat", "second", "secondary", "secret", "secretary", "secretly", "section", "sector",
"secure", "security", "see", "see about", "seed", "seek", "seem", "see to", "select", "selection", "self", "self-", "sell", "sell off", "sell out", "senate", "senator", "send", "send for", "send off", "senior",
"sense", "sensible", "sensitive", "sentence", "separate", "separate",
"separated", "separately", "separation", "September", "series",
"serious", "seriously", "servant", "serve", "service", "session", "set",
"set off", "set out", "settle", "settle down", "set up", "seven",
"seventeen", "seventh", "seventieth", "seventy", "several", "severe",
"severely", "sew", "sewing", "shade",
"shadow", "shake", "shall", "shallow", "shame", "shape", "shaped",
"share", "sharp", "sharply", "shave", "she", "sheep", "sheet", "shelf",
"shell", "shelter", "shift", "shine", "shiny", "ship", "shirt", "shock",
"shocked", "shocking", "shoe", "shoot", "shoot down", "shooting",
"shop", "shopping", "short", "shortly", "shot", "should", "shoulder",
"shout", "show", "shower", "show off", "show round", "show up", "shut",
"shut down", "shut in", "shut out", "shut up", "shy", "sick", "side",
"sideways", "sight", "sign", "signal", "signature", "significant",
"significantly", "silence", "silent", "silk", "silly", "silver",
"similar", "similarly", "simple", "simply", "since", "sincere",
"sincerely", "sing", "singer", "singing", "single", "sink", "sir",
"sister", "sit", "sit down", "site", "situation", "six", "sixteen",
"sixth", "sixtieth", "sixty", "size", "skilful", "skilfully", "skill",
"skilled", "skin", "skirt", "sky", "sleep", "sleeve", "slice", "slide",
"slight", "slightly", "slip", "slope", "slow", "slowly", "small",
"smart", "smash", "smell", "smile", "smoke", "smoking", "smooth",
"smoothly", "snake", "snow", "so", "soap", "social", "socially",
"society", "sock", "soft", "softly", "software", "soil", "soldier",
"solid", "solution", "solve", "some", "some", "somebody", "somehow",
"someone", "something", "sometimes", "somewhat", "somewhere", "son",
"song", "soon", "sore", "sorry", "sort", "sort out", "soul", "sound",
"soup", "sour", "source", "south", "southern", "space", "spare",
"speak", "speaker", "speak out", "speak up", "special", "specialist",
"specially", "specific", "specifically", "speech", "speed", "speed up",
"spell", "spelling", "spend", "spice", "spicy", "spider", "spin",
"spirit", "spiritual", "spite", "split", "split up", "spoil", "spoken",
"spoon", "sport", "spot", "spray", "spread", "spread out", "spring",
"square", "squeeze", "stable", "staff", "stage", "stair", "stamp",
"stand", "standard", "stand back", "stand by", "stand for", "stand out",
"stand up", "stand up for", "star", "stare", "start", "start off",
"start out", "start up", "state", "statement", "station", "statue",
"status", "stay", "stay away", "stay out of", "steadily", "steady",
"steal", "steam", "steel", "steep", "steeply", "steer", "step", "stick",
"stick out", "stick to", "stick up", "sticky", "stiff", "stiffly",
"still", "sting", "stir", "stock", "stomach", "stone", "stop", "store",
"storm", "story", "stove", "straight", "strain", "strange", "strangely",
"stranger", "strategy", "stream", "street", "strength", "stress",
"stressed", "stretch", "strict", "strictly", "strike", "striking",
"string", "strip", "stripe", "striped", "stroke", "strong", "strongly",
"structure", "struggle", "student", "studio", "study", "stuff",
"stupid", "style", "subject", "substance", "substantial",
"substantially", "substitute", "succeed", "success", "successful",
"successfully", "such", "suck", "sudden", "suddenly", "suffer",
"suffering", "sufficient", "sufficiently", "sugar", "suggest",
"suggestion", "suit", "suitable", "suitcase", "suited", "sum",
"summary", "summer", "sum up", "sun", "Sunday", "superior",
"supermarket", "supply", "support", "supporter", "suppose", "sure",
"surely", "surface", "surname", "surprise", "surprised", "surprising",
"surprisingly", "surround", "surrounding", "surroundings", "survey",
"survey", "survive", "suspect", "suspicion", "suspicious", "swallow",
"swear", "swearing", "sweat", "sweater", "sweep", "sweet", "swell",
"swelling", "swim", "swimming", "swimming pool", "swing", "switch",
"switch off", "swollen", "symbol", "sympathetic", "sympathy", "system",
"table", "tablet", "tackle", "tail", "take", "take away", "take back",
"take down", "take in", "take off", "take on", "take over", "take up",
"talk", "tall", "tank", "tap", "tape", "target", "task", "taste", "tax",
"taxi", "tea", "teach", "teacher", "teaching", "team", "tear", "tear", "tear up", "technical", "technique", "technology", "telephone",
"television", "tell", "tell off", "temperature", "temporarily",
"temporary", "ten", "tend", "tendency", "tension", "tent", "tenth",
"term", "terrible", "terribly", "test", "text", "than", "thank",
"thanks", "thank you", "that", "that", "the", "theatre", "their",
"theirs", "them", "theme", "themselves", "then", "theory", "there",
"therefore", "they", "thick", "thickly", "thickness", "thief", "thin",
"thing", "think", "think about", "thinking", "think of", "think of as",
"think over", "think up", "third", "thirsty", "thirteen", "thirteenth",
"thirtieth", "thirty", "this", "thorough", "thoroughly", "though",
"thought", "thousand", "thousandth", "thread", "threat", "threaten",
"threatening", "three", "throat", "through", "throughout", "throw",
"throw away", "throw out", "thumb", "Thursday", "thus", "ticket",
"tidy", "tie", "tie up", "tight", "tightly", "till", "time",
"timetable", "tin", "tiny", "tip", "tip over", "tire", "tired", "tire out", "tiring", "title", "to", "today", "toe", "together", "toilet",
"tomato", "tomorrow", "ton", "tone", "tongue", "tonight", "tonne",
"too", "tool", "tooth", "top", "topic", "total", "totally", "touch",
"tough", "tour", "tourist", "towards", "towel", "tower", "town", "toy",
"trace", "track", "trade", "trading", "tradition", "traditional",
"traditionally", "traffic", "train", "training", "transfer", "transfer",
"transform", "translate", "translation", "transparent", "transport",
"transport", "transportation", "trap", "travel", "traveller", "treat",
"treatment", "tree", "trend", "trial", "triangle", "trick", "trip",
"tropical", "trouble", "trousers", "truck", "true", "truly", "trust",
"truth", "try", "try on", "try out", "tube", "Tuesday", "tune",
"tunnel", "turn", "turn back", "turn down", "turn into", "turn off",
"turn on", "turn out", "turn over", "turn round", "turn to", "turn up",
"TV", "twelfth", "twelve", "twentieth", "twenty", "twice", "twin",
"twist", "twisted", "two", "type", "typical", "typically", "tyre", "the unemployed", "the unexpected", "ugly", "ultimate", "ultimately",
"umbrella", "unable", "unacceptable", "uncertain", "uncle",
"uncomfortable", "unconscious", "uncontrolled", "under", "underground",
"underneath", "understand", "understanding", "underwater", "underwear",
"undo", "unemployed", "unemployment", "unexpected", "unexpectedly",
"unfair", "unfairly", "unfortunate", "unfortunately", "unfriendly",
"unhappy", "uniform", "unimportant", "union", "unique", "unit", "unite",
"united", "universe", "university", "unkind", "unknown", "unless",
"unlike", "unlikely", "unload", "unlucky", "unnecessary", "unpleasant",
"unreasonable", "unsteady", "unsuccessful", "untidy", "until",
"unusual", "unusually", "unwilling", "unwillingly", "up", "upon",
"upper", "upset", "upset", "upsetting", "upside down", "upstairs",
"upward", "upwards", "urban", "urge", "urgent", "us", "use", "use",
"used", "used", "used to", "useful", "useless", "user", "use up",
"usual", "usually", "vacation", "valid", "valley", "valuable", "value",
"van", "variation", "varied", "variety", "various", "vary", "vast",
"vegetable", "vehicle", "venture", "version", "vertical", "very", "via",
"victim", "victory", "video", "view", "village", "violence", "violent",
"violently", "virtually", "virus", "visible", "vision", "visit",
"visitor", "vital", "vocabulary", "voice", "volume", "vote", "wage",
"waist", "wait", "waiter", "wake", "walk", "walking", "walk out", "walk up", "wall", "wallet", "wander", "want", "war", "warm", "warmth", "warm up", "warn", "warning", "wash", "wash away", "washing", "wash off",
"wash out", "wash up", "waste", "watch", "watch out", "watch out for",
"water", "wave", "way", "we", "weak", "weakness", "wealth", "weapon",
"wear", "wear away", "wear off", "wear out", "weather", "web",
"website", "wedding", "Wednesday", "week", "weekend", "weekly", "weigh",
"weight", "welcome", "well", "well known", "west", "western", "wet",
"what", "whatever", "wheel", "when", "whenever", "where", "whereas",
"wherever", "whether", "which", "while", "whisper", "whistle", "white",
"who", "whoever", "whole", "whom", "whose", "why", "wide", "widely",
"width", "wife", "wild", "wildly", "will", "willing", "willingly",
"willingness", "win", "wind", "wind", "window", "wine", "wing",
"winner", "winning", "winter", "wire", "wise", "wish", "with",
"withdraw", "within", "without", "witness", "woman", "wonder",
"wonderful", "wood", "wooden", "wool", "word", "work", "worker",
"working", "work out", "world", "worried", "worry", "worrying", "worse",
"worship", "worst", "worth", "would", "wound", "wounded", "wrap",
"wrapping", "wrist", "write", "write back", "write down", "writer",
"writing", "written", "wrong", "wrongly", "yard", "yawn", "yeah",
"year", "yellow", "yes", "yesterday", "yet", "you", "young", "your",
"yours", "yourself", "youth", "zero", "zone", "the", "the","the","the","the","the","the","the","the","the","the","the","the","the","the","the","you","you","you","you","you","you","you","you","you","you","is","is","is","is","is","is","is","is","is","is","is","is","is","is","is","are","are","are","are","are","are","are","are","are","are","are","are","are","I","I","I","I","I","I","I","I","I","I","I","I","I","I","I","I","a","a","a","a","a","a","a","a","a","a","a","a","a","a","an","an","an","an","an","an","an","an","an","an","an","an","an","an","with","with","with","with","with","with","with","with","with","with","with","with","with","with",
};

    List<string> discoveredSquares = new List<string>(); /* Christopher Columbot */
    Dictionary<string, int> numMoves = new Dictionary<string, int>(); /* Equality/Inequality Bot */
    int targetDistance = 1; /* Counting Bot */
    bool targetPossible = false;
    int numTurns = 10; /* Migrating Bot */
    coords targetCoords = new coords(-1, -1);
    NextMove bestNextMove = null; /* Bot With a Plot */
    bool isMovePreloaded = false;
    List<NextMove> recentMovesBH = new List<NextMove>(); /* Bothoven */
    public static List<int> bhNotesToPlay = new List<int>();
    List<int> weights = new List<int>(); /* Weighting Bot */
    int turns = 0;
    int turnsSinceLastMsg = 5;
    float botPointsLastTurn = 0; /* Bot That Does Stuff */
    float oppPointsLastTurn = 0;
    int movesWithoutCapture = 0;
    List<NextMove> recentMoves = new List<NextMove>();
    bool firstTurn = true; /* Nearsighted/Farsighted Bot */
    int sightDist;
    Dictionary<string, coords> oppPiecePositions = new Dictionary<string, coords>(); /* Bot of War */

    private bool isGuarded(BotTemplate bot, BoardState bs, int color, coords coords)
	{
		bool isGuarded = false;
		var attacks = getAllPossibleBotAttacks(bot, bs, color);

		string coordsStr = "";
		coordsStr += (coords.x).ToString();
		coordsStr += (coords.y).ToString();

		foreach (var piece in attacks.pieceMoveList)
		{
			foreach (var attack in piece.moves)
			{
				string attackStr = "";
				attackStr += (attack.x).ToString();
				attackStr += (attack.y).ToString();
				if (attackStr == coordsStr)
				{
					isGuarded = true;
				}
			}
		}
		return isGuarded;
	}

    private bool isGuardedT(BotTemplate bot, BoardState bs, int color, coords coords)
    {
        bool isGuarded = false;
        var attacks = getAllTheoreticalBotAttacks(bot, bs, color);

        string coordsStr = "";
        coordsStr += (coords.x).ToString();
        coordsStr += (coords.y).ToString();

        foreach (var piece in attacks.pieceMoveList)
        {
            foreach (var attack in piece.moves)
            {
                string attackStr = "";
                attackStr += (attack.x).ToString();
                attackStr += (attack.y).ToString();
                if (attackStr == coordsStr)
                {
                    isGuarded = true;
                }
            }
        }
        return isGuarded;
    }

    private bool isGuardedBOW(BotTemplate bot, BoardState bs, int color, coords coords)
    {
        bool isGuarded = false;
        var attacks = getAllPossibleBotMoves(bot, bs, color);

        string coordsStr = "";
        coordsStr += (coords.x).ToString();
        coordsStr += (coords.y).ToString();

        foreach (var piece in attacks.pieceMoveList)
        {
            foreach (var attack in piece.moves)
            {
                string attackStr = "";
                attackStr += (attack.x).ToString();
                attackStr += (attack.y).ToString();
                if (attackStr == coordsStr)
                {
                    isGuarded = true;
                }
            }
        }
        return isGuarded;
    }

    public float boardControl(BotTemplate bot, BoardState bs, int color)
    {
        float boardControl;
        List<coords> controlledSquares = new List<coords>();
        var attacks = getAllTheoreticalBotAttacks(bot, bs, color);

        foreach (var piece in attacks.pieceMoveList)
        {
            foreach (var attack in piece.moves)
            {
                bool inList = false;
                foreach (coords square in controlledSquares)
                {
                    if (square.x == attack.x && square.y == attack.y)
                    {
                        inList = true;
                    }
                }
                if (inList == false)
                {
                    controlledSquares.Add(attack);
                }
            }
        }

        boardControl = controlledSquares.Count;
        return boardControl;
    }

    private List<Piece> getGuards(BotTemplate bot, BoardState bs, int color, coords coords)
    {
        List<Piece> guards = new List<Piece>();
        var attacks = getAllTheoreticalBotAttacks(bot, bs, color);

        string coordsStr = "";
        coordsStr += (coords.x).ToString();
        coordsStr += (coords.y).ToString();

        foreach (var piece in attacks.pieceMoveList)
        {
            bool isPieceGuarding = false;
            foreach (var attack in piece.moves)
            {
                string attackStr = "";
                attackStr += (attack.x).ToString();
                attackStr += (attack.y).ToString();
                if (attackStr == coordsStr)
                {
                    isPieceGuarding = true;
                }
            }
            if (isPieceGuarding == true)
            {
                guards.Add(piece.piece);
            }
        }
        return guards;
    }

    private List<Piece> getAttacking(BotTemplate bot, BoardState bs, int color, Piece piece)
    {
        List<Piece> Attacking = new List<Piece>();
        var attacks = getIsolatedStatePieceAttacks(piece, bs, false, false);
        List<Piece> oppPieces = getPiecesOnBoardState(bs, color * -1);

        foreach (Piece piece_ in oppPieces)
        {
            string pieceStr = "";
            pieceStr += (piece_.position.x).ToString();
            pieceStr += (piece_.position.y).ToString();
            bool isPieceAttacked = false;
            foreach (coords coords in attacks)
            {
                string coordsStr = "";
                coordsStr += (coords.x).ToString();
                coordsStr += (coords.y).ToString();
                if (coordsStr == pieceStr)
                {
                    isPieceAttacked = true;
                }
            }
            if (isPieceAttacked == true)
            {
                Attacking.Add(piece_);
            }
        }
        return Attacking;
    }

    private bool checkIfStalemate(BoardState bs, int color)
    {
        List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(bs, color);

        foreach (Piece pieceOpp in piecesOnBoardOpp)
        {
            List<NextMove> pieceMoves = getAllPossibleBotPieceMoves(bs, pieceOpp);

            foreach (NextMove move in pieceMoves)
            {
                Piece piece;
                coords coords;

                Move mv = move.move;
                piece = mv.p;
                coords = mv.coords;

                BoardState clonestate = simulatePieceMove(this, bs, piece, coords);

                coords oppKingPos = new coords(-1, -1);

                if (isolatedGetKing(clonestate, color) != null)
                {
                    oppKingPos = isolatedGetKing(clonestate, color).position;
                }

                bool inCheck_ = isGuarded(this, clonestate, color * -1, oppKingPos);

                if (inCheck_ == false)
                {
                    return false;
                }
            }
        }

        return true;
    }

    override

    public NextMove nextMove()
    {
        System.Random botSelect = new System.Random();
        int botIndex = botSelect.Next(27);

        if (isMovePreloaded)
        {
            botIndex = 13;
        }

        if (botIndex != 16)
        {
            bhNotesToPlay.Clear();
        }

        if (botIndex == 0)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Pawn Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    if (piece.baseType == "Pawn")
                    {
                        botPoints += 100;
                    }

                    if (piece.baseType == "Misc")
                    {
                        botPoints += 100;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 1)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects BOTential");

            float bestNumMoves = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float leastMovesAfterOpp = 100000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<NextMove> allMovesNext = getAllPossibleBotMovesAndAbilities(this, cloneState_, this.color);

                    if (allMovesNext.Count < leastMovesAfterOpp)
                    {
                        leastMovesAfterOpp = allMovesNext.Count;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (leastMovesAfterOpp >= bestNumMoves)
                {
                    if (leastMovesAfterOpp > bestNumMoves)
                    {
                        validMoves.Clear();
                    }

                    bestNumMoves = leastMovesAfterOpp;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 2)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Shield Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                coords kingCoords = new coords(-1, -1);
                foreach (Piece item in piecesOnBoard)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                float botPointsT = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    float distance = 0;
                    if (kingCoords.x == -1)
                    {
                        distance += 0;
                    }
                    else
                    {
                        distance += Math.Abs(item.position.x - kingCoords.x) + Math.Abs(item.position.y - kingCoords.y);
                    }
                    botPointsT += (distance * -1) / 2;
                }

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    botPoints += botPointsT;

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 3)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Assassin Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);
                List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(cloneState, this.color * -1);

                coords kingCoords = new coords(-1, -1);
                foreach (Piece item in piecesOnBoardOpp)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                float botPointsT = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    float distance = -14;
                    if (kingCoords.x == -1)
                    {
                        distance += 0;
                    }
                    else
                    {
                        distance += Math.Abs(item.position.x - kingCoords.x) + Math.Abs(item.position.y - kingCoords.y);
                    }
                    botPointsT += (distance * -1) / 2;
                }

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    botPoints += botPointsT;

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 4)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects One Piece Random Bot");

            List<Piece> piecesOnBoard = getPiecesOnBoardState(this.currentBoardState, this.color);

            System.Random rnd = new System.Random();
            var index = rnd.Next(piecesOnBoard.Count);
            Piece chosenPiece = piecesOnBoard[index];

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;
                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    if (piece == chosenPiece)
                    {
                        botPoints += 100;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;

                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;

            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];
            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 5)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Adventurous King Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    if (piece.baseType == "King")
                    {
                        botPoints += (5 + coords.y);
                    }

                    if (piece.baseType == "Misc")
                    {
                        botPoints += 100;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 6)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Restrictor Bot");

            float bestOppNumMoves = 100000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                coords kingCoords;
                kingCoords.x = 0;
                kingCoords.y = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(cloneState, this.color * -1);

                coords kingCoordsOpp;
                kingCoordsOpp.x = 0;
                kingCoordsOpp.y = 0;

                foreach (Piece item in piecesOnBoardOpp)
                {
                    if (item.baseType == "King")
                    {
                        kingCoordsOpp = item.position;
                    }
                }

                bool checkOpp = false;
                bool inCheck = false;

                if (kingCoordsOpp.x != 0 && kingCoordsOpp.y != 0)
                {
                    checkOpp = isGuarded(this, cloneState, this.color, kingCoordsOpp);
                }

                if (kingCoords.x != 0 && kingCoords.y != 0)
                {
                    inCheck = isGuarded(this, cloneState, this.color * -1, kingCoords);
                }

                int moveScore = 1000000;

                if (inCheck == false)
                {
                    moveScore = allMovesOpp.Count;
                }
                else
                {
                    moveScore = 100000000;
                }

                if (checkOpp == true)
                {
                    moveScore -= 1000000;
                }

                if (bestOppNumMoves >= moveScore)
                {
                    if (bestOppNumMoves > moveScore)
                    {
                        validMoves.Clear();
                    }

                    bestOppNumMoves = moveScore;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();

            if (validMoves.Count == 0)
            {
                return getRandomBotMove(this);
            }

            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 7)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Christopher Columbot");

            List<string> undiscoveredSquares_ = new List<string>();
            for (int x = 1; x < 9; x++)
            {
                for (int y = 1; y < 9; y++)
                {
                    string str = "";
                    str += x.ToString();
                    str += y.ToString();

                    if (discoveredSquares.Contains(str) == false)
                    {
                        undiscoveredSquares_.Add(str);
                    }
                }
            }

            foreach (string square in undiscoveredSquares_)
            {
                string x = square[0].ToString();
                string y = square[1].ToString();
                int X = int.Parse(x);
                int Y = int.Parse(y);

                highlightSquare(findSquare(X, Y), Color.yellow);
            }

            List<Piece> piecesOnBoard = getPiecesOnBoardState(this.currentBoardState, this.color);

            foreach (Piece piece_ in piecesOnBoard)
            {
                string pieceStr = "";
                pieceStr += (piece_.position.x).ToString();
                pieceStr += (piece_.position.y).ToString();
                if (discoveredSquares.Contains(pieceStr) == false)
                {
                    discoveredSquares.Add(pieceStr);
                    //Debug.Log("New Square discovered at " + pieceStr + ". " + discoveredSquares.Count() + " total.");
                }
            }

            int xs = discoveredSquares[0][0];
            int ys = discoveredSquares[0][1];
            highlightSquare(findSquare(xs, ys), Color.orange);

            float bestMoveDiff = -1000;
            Dictionary<NextMove, float> validMoves = new Dictionary<NextMove, float>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;
                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    string coordsStr = "";
                    coordsStr += (coords.x).ToString();
                    coordsStr += (coords.y).ToString();

                    if (discoveredSquares.Contains(coordsStr) == false)
                    {
                        botPoints += 4;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }

                }

                List<string> undiscoveredSquares = new List<string>();
                for (int x = 1; x < 9; x++)
                {
                    for (int y = 1; y < 9; y++)
                    {
                        string str = "";
                        str += x.ToString();
                        str += y.ToString();

                        if (discoveredSquares.Contains(str) == false)
                        {
                            undiscoveredSquares.Add(str);
                        }
                    }
                }

                List<Piece> piecesOnBoard_ = getPiecesOnBoardState(cloneState, this.color);

                float botPointsT = 0;
                foreach (Piece piece__ in piecesOnBoard_)
                {
                    foreach (string square in undiscoveredSquares)
                    {
                        float distance = 0;
                        distance += Math.Abs(piece__.position.x - square[0]) + Math.Abs(piece__.position.y - square[1]);
                        botPointsT += distance;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;

                    validMoves.Add(nextMove, botPointsT);
                }

                this.currentBoardState = originalBoardState;

            }

            List<NextMove> validMovesL = new List<NextMove>();
            float bestDistance = 99999999999999;

            foreach (NextMove vMove in validMoves.Keys)
            {
                if (validMoves[vMove] <= bestDistance)
                {
                    if (validMoves[vMove] < bestDistance)
                    {
                        validMovesL.Clear();
                    }

                    bestDistance = validMoves[vMove];

                    validMovesL.Add(vMove);
                }
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMovesL.Count);

            NextMove move = validMovesL[rndIdx];
            coords mvCoords;
            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
                mvCoords = move.move.coords;
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                mvCoords = move.ability.coords;
            }

            string finalStr = "";
            finalStr += (mvCoords.x).ToString();
            finalStr += (mvCoords.y).ToString();

            if (discoveredSquares.Contains(finalStr) == false)
            {
                discoveredSquares.Add(finalStr);
                //Debug.Log("New Square discovered at " + finalStr + ". " + discoveredSquares.Count() + " total.");
            }

            return move;
        }

        else if (botIndex == 8)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Botdefender");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;
                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                int guardPoints = 0;

                foreach (Piece piece_ in piecesOnBoard)
                {
                    if (isGuardedT(this, cloneState, this.color, piece_.position) == true)
                    {
                        guardPoints += 5;
                    }
                }

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    botPoints += guardPoints;

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;

                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;

            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];
            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 9)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Equality Bot");

            List<Piece> piecesOnBoard = getPiecesOnBoardState(this.currentBoardState, this.color);

            foreach (Piece piece_ in piecesOnBoard)
            {
                if (numMoves.ContainsKey(piece_.name) == false)
                {
                    numMoves.Add(piece_.name, 0);
                }
            }

            float bestMoveDiff = -100000000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;
                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                List<Piece> piecesOnBoard_ = getPiecesOnBoardState(cloneState, this.color);

                coords kingCoords;
                kingCoords.x = 0;
                kingCoords.y = 0;

                foreach (Piece item in piecesOnBoard_)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                bool inCheck = false;

                if (kingCoords.x != 0 && kingCoords.y != 0)
                {
                    inCheck = isGuarded(this, cloneState, this.color * -1, kingCoords);
                }

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    botPoints -= numMoves[piece.name] * 100;

                    if (inCheck == true)
                    {
                        botPoints -= 10000;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;

                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;

            }

            if (validMoves.Count == 0)
            {
                validMoves = allMoves;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];
            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
                numMoves[move.move.p.name] += 1;
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                numMoves[move.ability.piece.name] += 1;
            }

            return move;
        }

        else if (botIndex == 10)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Counting Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                float moveDistance = 0;

                if (moveType == "move")
                {
                    coords oldPos = piece.position;
                    coords newPos = coords;

                    moveDistance = Math.Abs(newPos.x - oldPos.x) + Math.Abs(newPos.y - oldPos.y);
                }

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                coords kingCoords;
                kingCoords.x = 0;
                kingCoords.y = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                bool inCheck = false;

                if (kingCoords.x != 0 && kingCoords.y != 0)
                {
                    inCheck = isGuarded(this, cloneState, this.color * -1, kingCoords);
                }

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    if (inCheck == true)
                    {
                        botPoints -= 200;
                    }

                    if (moveDistance == targetDistance && inCheck == false)
                    {
                        botPoints += 100;
                        targetPossible = true;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }

            if (targetPossible == true)
            {
                targetDistance += 1;
                targetPossible = false;
            }
            else
            {
                targetDistance = 1;
            }
            return move;
        }

        else if (botIndex == 11)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Laser Bot");

            float bestMoveDiff = -1000;
            Dictionary<NextMove, float> validMoves = new Dictionary<NextMove, float>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(cloneState, this.color * -1);

                coords kingCoordsOpp;
                kingCoordsOpp.x = 0;
                kingCoordsOpp.y = 0;

                foreach (Piece item in piecesOnBoardOpp)
                {
                    if (item.baseType == "King")
                    {
                        kingCoordsOpp = item.position;
                    }
                }

                bool checkOpp = false;

                if (kingCoordsOpp.x != 0 && kingCoordsOpp.y != 0)
                {
                    checkOpp = isGuarded(this, cloneState, this.color, kingCoordsOpp);
                }

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;
                int numPinMoves = 0;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    List<Piece> piecesOnBoardOpp_ = getPiecesOnBoardState(cloneState_, this.color * -1);

                    coords kingCoordsOpp_;
                    kingCoordsOpp_.x = 0;
                    kingCoordsOpp_.y = 0;

                    foreach (Piece item in piecesOnBoardOpp_)
                    {
                        if (item.baseType == "King")
                        {
                            kingCoordsOpp_ = item.position;
                        }
                    }

                    bool checkOpp_ = false;

                    if (kingCoordsOpp_.x != 0 && kingCoordsOpp_.y != 0)
                    {
                        checkOpp_ = isGuarded(this, cloneState_, this.color, kingCoordsOpp_);
                    }

                    if (checkOpp_ == true)
                    {
                        if (checkOpp == false && pieceOpp.baseType != "King")
                        {
                            numPinMoves += 1;
                        }
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (checkOpp == true)
                {
                    bestOppMoveDiff += 2.5f;
                }

                bestOppMoveDiff += (numPinMoves * 0.5f);

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);
                List<Piece> piecesOnBoardOpp__ = getPiecesOnBoardState(cloneState, this.color * -1);

                coords kingCoords = new coords(-1, -1);
                foreach (Piece item in piecesOnBoardOpp__)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                float botPointsT = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    float distance = 0;
                    if (kingCoords.x == -1)
                    {
                        distance += 0;
                    }
                    else
                    {
                        distance += Math.Abs(item.position.x - kingCoords.x) + Math.Abs(item.position.y - kingCoords.y);
                    }
                    botPointsT += distance;
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove, botPointsT);
                }

                this.currentBoardState = originalBoardState;
            }

            List<NextMove> validMovesL = new List<NextMove>();
            float bestDistance = 99999999999999;

            foreach (NextMove vMove in validMoves.Keys)
            {
                if (validMoves[vMove] <= bestDistance)
                {
                    if (validMoves[vMove] < bestDistance)
                    {
                        validMovesL.Clear();
                    }

                    bestDistance = validMoves[vMove];

                    validMovesL.Add(vMove);
                }
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMovesL.Count);

            NextMove move = validMovesL[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 12)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Migrating Bot");

            if (targetCoords.x != 0 && targetCoords.y != 0)
            {
                highlightSquare(findSquare(targetCoords.x, targetCoords.y), Color.cyan);
            }

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);
                List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(cloneState, this.color * -1);

                float botPointsT = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    float distance = -14;
                    if (targetCoords.x == -1)
                    {
                        distance += 0;
                    }
                    else
                    {
                        distance += Math.Abs(item.position.x - targetCoords.x) + Math.Abs(item.position.y - targetCoords.y);
                    }
                    botPointsT += (distance * -1) / 2;
                }

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    botPoints += botPointsT;

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }

            numTurns += 1;

            if (numTurns >= 10)
            {
                System.Random random = new System.Random();
                targetCoords.x = random.Next(1, 9);
                targetCoords.y = random.Next(1, 9);
                numTurns = 0;
            }

            return move;
        }

        else if (botIndex == 13)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Bot With a Plot");

            if (isMovePreloaded == false)
            {
                float bestMoveDiff = -1000;
                List<NextMove> validMoves = new List<NextMove>();
                List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);
                NextMove bestResponseToOppBestResponse = null;

                foreach (NextMove nextMove in allMoves)
                {
                    Piece piece;
                    coords coords;
                    string moveType = nextMove.moveType;

                    if (moveType == "move")
                    {
                        Move mv = nextMove.move;

                        piece = mv.p;
                        coords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMove.ability;

                        piece = pa.piece;
                        coords = pa.coords;
                    }

                    UndoMove undo;

                    if (moveType == "move")
                    {
                        undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                    }
                    else
                    {
                        undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                    }

                    coords kingPos = new coords(-1, -1);
                    List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                    foreach (Piece item in piecesOnBoard1)
                    {
                        if (item.baseType == "King")
                        {
                            kingPos = item.position;
                        }
                    }

                    bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                    List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                    float bestOppMoveDiff = +1000;
                    NextMove bestResponseToOppBestMove = null;

                    foreach (NextMove nextMoveOpp in allMovesOpp)
                    {
                        Piece pieceOpp;
                        coords coordsOpp;

                        string moveTypeOpp = nextMoveOpp.moveType;

                        if (moveTypeOpp == "move")
                        {
                            Move mv = nextMoveOpp.move;

                            pieceOpp = mv.p;
                            coordsOpp = mv.coords;
                        }
                        else
                        {
                            PieceAbility pa = nextMoveOpp.ability;

                            pieceOpp = pa.piece;
                            coordsOpp = pa.coords;
                        }

                        UndoMove undo_ = null;

                        if (moveTypeOpp == "move")
                        {
                            undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                        }
                        else
                        {
                            undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                        }

                        List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                        float bestMoveDiff2 = -1000;
                        NextMove bestNextMove_ = null;

                        foreach (NextMove nextMove2 in allMoves2)
                        {
                            Piece piece2;
                            coords coords2;
                            string moveType2 = nextMove2.moveType;

                            if (moveType2 == "move")
                            {
                                Move mv2 = nextMove2.move;

                                piece2 = mv2.p;
                                coords2 = mv2.coords;
                            }
                            else
                            {
                                PieceAbility pa2 = nextMove2.ability;

                                piece2 = pa2.piece;
                                coords2 = pa2.coords;
                            }

                            UndoMove undo2 = null;

                            if (moveType2 == "move")
                            {
                                undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                            }
                            else
                            {
                                undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                            }

                            List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                            float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                            float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                            float diff = botPoints - oppPoints;
                            if (diff > bestMoveDiff2)
                            {
                                bestMoveDiff2 = diff;
                                bestNextMove_ = nextMove2;
                            }

                            undoMove(undo2, this.currentBoardState);

                        }

                        if (bestOppMoveDiff > bestMoveDiff2)
                        {
                            bestOppMoveDiff = bestMoveDiff2;
                            bestResponseToOppBestMove = bestNextMove_;
                        }

                        undoMove(undo_, this.currentBoardState);
                    }

                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                        bestMoveDiff = bestOppMoveDiff;
                        validMoves.Add(nextMove);
                        bestResponseToOppBestResponse = bestResponseToOppBestMove;
                    }

                    undoMove(undo, this.currentBoardState);
                }

                System.Random rand = new System.Random();
                int rndIdx = rand.Next(validMoves.Count);

                if (validMoves.Count == 0)
                {
                    return getRandomBotMove(this);
                }

                NextMove move = validMoves[rndIdx];

                if (move.moveType == "move")
                {
                    move.move.p = getOriginalPieceFromClone(move.move.p);
                }
                else
                {
                    move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                }

                bestNextMove = bestResponseToOppBestResponse;
                isMovePreloaded = true;
                return move;
            }

            else
            {
                isMovePreloaded = false;
                return bestNextMove;
            }
        }

        else if (botIndex == 14)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Mercenary Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                float bestOppMoveDiff = +1000;
                NextMove bestOppNextMove;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        List<Piece> piecesOnBoard = getPiecesOnBoardState(this.currentBoardState, this.color);
                        List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

                        coords kingCoords = new coords(-1, -1);
                        foreach (Piece item in piecesOnBoardOpp)
                        {
                            if (item.baseType == "King")
                            {
                                kingCoords = item.position;
                            }
                        }

                        float botPointsT = 0;

                        foreach (Piece item in piecesOnBoard)
                        {
                            float distance = -14;
                            if (kingCoords.x == -1)
                            {
                                distance += 0;
                            }
                            else
                            {
                                distance += Math.Abs(item.position.x - kingCoords.x) + Math.Abs(item.position.y - kingCoords.y);
                            }
                            botPointsT += (distance * -1) / 2;
                        }

                        botPoints += botPointsT;

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff > bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 15)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Balance Bot");

            List<float> POB = getPointsOnBoardState(this.currentBoardState, true);
            float points = this.color == 1 ? POB[0] : POB[1];
            float pointsOpp = this.color == -1 ? POB[0] : POB[1];

            if (points < pointsOpp)
            {
                float bestMoveDiff = -1000;
                List<NextMove> validMoves = new List<NextMove>();
                List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                foreach (NextMove nextMove in allMoves)
                {
                    Piece piece;
                    coords coords;
                    string moveType = nextMove.moveType;

                    if (moveType == "move")
                    {
                        Move mv = nextMove.move;

                        piece = mv.p;
                        coords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMove.ability;

                        piece = pa.piece;
                        coords = pa.coords;
                    }

                    UndoMove undo;

                    if (moveType == "move")
                    {
                        undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                    }
                    else
                    {
                        undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                    }

                    coords kingPos = new coords(-1, -1);
                    List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                    foreach (Piece item in piecesOnBoard1)
                    {
                        if (item.baseType == "King")
                        {
                            kingPos = item.position;
                        }
                    }

                    bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                    List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                    float bestOppMoveDiff = +1000;
                    NextMove bestOppNextMove;

                    foreach (NextMove nextMoveOpp in allMovesOpp)
                    {
                        Piece pieceOpp;
                        coords coordsOpp;

                        string moveTypeOpp = nextMoveOpp.moveType;

                        if (moveTypeOpp == "move")
                        {
                            Move mv = nextMoveOpp.move;

                            pieceOpp = mv.p;
                            coordsOpp = mv.coords;
                        }
                        else
                        {
                            PieceAbility pa = nextMoveOpp.ability;

                            pieceOpp = pa.piece;
                            coordsOpp = pa.coords;
                        }

                        UndoMove undo_ = null;

                        if (moveTypeOpp == "move")
                        {
                            undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                        }
                        else
                        {
                            undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                        }

                        List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                        float bestMoveDiff2 = -1000;

                        foreach (NextMove nextMove2 in allMoves2)
                        {
                            Piece piece2;
                            coords coords2;
                            string moveType2 = nextMove2.moveType;

                            if (moveType2 == "move")
                            {
                                Move mv2 = nextMove2.move;

                                piece2 = mv2.p;
                                coords2 = mv2.coords;
                            }
                            else
                            {
                                PieceAbility pa2 = nextMove2.ability;

                                piece2 = pa2.piece;
                                coords2 = pa2.coords;
                            }

                            UndoMove undo2 = null;

                            if (moveType2 == "move")
                            {
                                undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                            }
                            else
                            {
                                undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                            }

                            List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                            float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                            float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                            if (inCheck == true)
                            {
                                botPoints -= 100;
                            }

                            float diff = botPoints - oppPoints;
                            if (diff > bestMoveDiff2)
                            {
                                bestMoveDiff2 = diff;
                            }

                            undoMove(undo2, this.currentBoardState);

                        }

                        if (bestOppMoveDiff > bestMoveDiff2)
                        {
                            bestOppMoveDiff = bestMoveDiff2;
                        }

                        undoMove(undo_, this.currentBoardState);
                    }

                    if (bestOppMoveDiff >= bestMoveDiff)
                    {
                        if (bestOppMoveDiff > bestMoveDiff)
                        {
                            validMoves.Clear();
                        }

                        bestMoveDiff = bestOppMoveDiff;
                        validMoves.Add(nextMove);
                    }

                    undoMove(undo, this.currentBoardState);
                }

                System.Random rand = new System.Random();
                int rndIdx = rand.Next(validMoves.Count);

                NextMove move = validMoves[rndIdx];

                if (move.moveType == "move")
                {
                    move.move.p = getOriginalPieceFromClone(move.move.p);
                }
                else
                {
                    move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                }
                return move;
            }

            else if (points == pointsOpp)
            {
                float bestMoveDiff = -1000;
                List<NextMove> validMoves = new List<NextMove>();
                List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                foreach (NextMove nextMove in allMoves)
                {
                    Piece piece;
                    coords coords;
                    string moveType = nextMove.moveType;

                    if (moveType == "move")
                    {
                        Move mv = nextMove.move;

                        piece = mv.p;
                        coords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMove.ability;

                        piece = pa.piece;
                        coords = pa.coords;
                    }

                    BoardState originalBoardState = this.currentBoardState;

                    BoardState cloneState;
                    if (moveType == "move")
                    {
                        cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                    }
                    else
                    {
                        cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                    }
                    this.currentBoardState = cloneState;

                    List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                    NextMove bestOppNextMove;
                    float bestOppMoveDiff = +1000;

                    foreach (NextMove nextMoveOpp in allMovesOpp)
                    {
                        Piece pieceOpp;
                        coords coordsOpp;

                        string moveTypeOpp = nextMoveOpp.moveType;

                        if (moveTypeOpp == "move")
                        {
                            Move mv = nextMoveOpp.move;

                            pieceOpp = mv.p;
                            coordsOpp = mv.coords;
                        }
                        else
                        {
                            PieceAbility pa = nextMoveOpp.ability;

                            pieceOpp = pa.piece;
                            coordsOpp = pa.coords;
                        }

                        BoardState originalBoardState_ = this.currentBoardState;
                        BoardState cloneState_;
                        if (moveTypeOpp == "move")
                        {
                            cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                        }
                        else
                        {
                            cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                        }
                        this.currentBoardState = originalBoardState_;

                        List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        float diff = botPoints - oppPoints;
                        if (diff < bestOppMoveDiff)
                        {
                            bestOppMoveDiff = diff;
                            bestOppNextMove = nextMoveOpp;
                        }
                    }

                    if (bestOppMoveDiff >= bestMoveDiff)
                    {
                        if (bestOppMoveDiff > bestMoveDiff)
                        {
                            validMoves.Clear();
                        }

                        bestMoveDiff = bestOppMoveDiff;
                        validMoves.Add(nextMove);
                    }

                    this.currentBoardState = originalBoardState;
                }

                System.Random rand = new System.Random();
                int rndIdx = rand.Next(validMoves.Count);

                NextMove move = validMoves[rndIdx];

                if (move.moveType == "move")
                {
                    move.move.p = getOriginalPieceFromClone(move.move.p);
                }
                else
                {
                    move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                }
                return move;
            }

            else
            {
                float bestMoveDiff = -1000;
                List<NextMove> validMoves = new List<NextMove>();
                List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                foreach (NextMove nextMove in allMoves)
                {
                    Piece piece;
                    coords coords;
                    string moveType = nextMove.moveType;

                    if (moveType == "move")
                    {
                        Move mv = nextMove.move;

                        piece = mv.p;
                        coords = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMove.ability;

                        piece = pa.piece;
                        coords = pa.coords;
                    }

                    BoardState originalBoardState = this.currentBoardState;

                    BoardState cloneState;
                    if (moveType == "move")
                    {
                        cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                    }
                    else
                    {
                        cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                    }
                    this.currentBoardState = cloneState;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];


                    float diff = botPoints - oppPoints;
                    if (diff >= bestMoveDiff)
                    {
                        if (diff > bestMoveDiff)
                        {
                            validMoves.Clear();
                        }

                        bestMoveDiff = diff;
                        validMoves.Add(nextMove);
                    }

                    this.currentBoardState = originalBoardState;
                }

                System.Random rand = new System.Random();
                int rndIdx = rand.Next(validMoves.Count);

                NextMove move = validMoves[rndIdx];

                if (move.moveType == "move")
                {
                    move.move.p = getOriginalPieceFromClone(move.move.p);
                }
                else
                {
                    move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                }
                return move;
            }
        }

        else if (botIndex == 16)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Bothoven");

            var dict = new Dictionary<int, int>();
            var noteDict = new Dictionary<int, int>();
            var noteValueDict = new Dictionary<int, int>();

            for (int i = 1; i < 9; i++)
            {
                dict[i] = i + 7;
            }

            noteDict[1] = 1;
            noteDict[2] = 3;
            noteDict[3] = 5;
            noteDict[4] = 6;
            noteDict[5] = 8;
            noteDict[6] = 10;
            noteDict[7] = 11;
            noteDict[8] = 12;

            noteValueDict[1] = -50;
            noteValueDict[2] = 1;
            noteValueDict[3] = 3;
            noteValueDict[4] = 3;
            noteValueDict[5] = 4;
            noteValueDict[6] = 1;
            noteValueDict[7] = 5;
            noteValueDict[8] = 2;
            noteValueDict[9] = 3;
            noteValueDict[10] = 3;
            noteValueDict[11] = -50;

            float bestMoveValue = -10000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;
                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard_ = getPiecesOnBoardState(cloneState, this.color);
                foreach (Piece item in piecesOnBoard_)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, cloneState, this.color * -1, kingPos);

                float moveValue = 0;
                List<int> notes = new List<int>();
                notes.Add(coords.x - 1);

                List<int> notes_ = new List<int>();

                foreach (Piece piece1 in piecesOnBoard_)
                {
                    if (piece1.position.y == coords.y && notes_.Contains(piece1.position.x) == false)
                    {
                        notes_.Add(piece1.position.x);
                        notes.Add(dict[piece1.position.x]);
                    }
                }

                float noteScore = 0;
                int numCombos = 0;

                foreach (int note in notes_)
                {
                    foreach (int note_ in notes_)
                    {
                        if (note != note_)
                        {
                            int distance = Math.Abs(noteDict[note] - noteDict[note_]);

                            if (note == coords.x || note_ == coords.x)
                            {
                                noteScore += noteValueDict[distance] * 1.5f;
                            }
                            else
                            {
                                noteScore += noteValueDict[distance];
                            }
                            numCombos += 1;
                        }
                    }
                }

                float averageNoteScore = noteScore / numCombos;

                moveValue = averageNoteScore;

                if (numCombos == 0)
                {
                    moveValue = 0.5f;
                }

                if (notes_.Count == 3)
                {
                    moveValue *= 1.5f;
                }

                if (notes_.Count() > 4)
                {
                    moveValue = -500;
                }

                if (inCheck == true)
                {
                    moveValue = -5000;
                }

                foreach (NextMove recentMove in recentMovesBH)
                {
                    Piece pieceT;
                    coords coordsT;
                    if (recentMove.moveType == "move")
                    {
                        Move mvT = recentMove.move;
                        pieceT = mvT.p;
                        coordsT = mvT.coords;
                    }
                    else
                    {
                        PieceAbility paT = recentMove.ability;

                        pieceT = paT.piece;
                        coordsT = paT.coords;
                    }

                    if (pieceT.name == piece.name && coordsT.x == coords.x && coordsT.y == coords.y)
                    {
                        moveValue -= 800;
                    }

                }

                if (moveValue >= bestMoveValue)
                {
                    if (moveValue > bestMoveValue)
                    {
                        validMoves.Clear();
                    }

                    bestMoveValue = moveValue;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            var nextMoveVars = getNextMoveVars(move);
            Piece piece2 = nextMoveVars.piece;
            coords coords2 = nextMoveVars.coords;
            string moveType2 = nextMoveVars.moveType;

            UndoMove undo;

            if (moveType2 == "move")
            {
                undo = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
            }
            else
            {
                undo = undo_simulatePieceAbility(this.currentBoardState, move.ability);
            }

            bhNotesToPlay.Clear();

            int rootNote = coords2.x - 1;
            bhNotesToPlay.Add(rootNote);

            List<Piece> piecesOnBoard = getPiecesOnBoardState(this.currentBoardState, this.color);

            foreach (Piece piece in piecesOnBoard)
            {
                if (piece.position.y == coords2.y)
                {
                    int note = dict[piece.position.x];
                    bhNotesToPlay.Add(note);
                }
            }

            recentMovesBH.Add(move);

            if (recentMovesBH.Count >= 3)
            {
                recentMovesBH.Remove(recentMovesBH[0]);
            }

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 17)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects 1.5 Move Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff > bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 18)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects YOLO Bot");

            float bestDistance = 100000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            Dictionary<Piece, float> originalDistances = new Dictionary<Piece, float>();

            List<Piece> piecesOnBoardPreMove = getPiecesOnBoardState(this.currentBoardState, this.color);
            List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

            coords kingCoordsOpp;
            kingCoordsOpp.x = 0;
            kingCoordsOpp.y = 0;

            foreach (Piece item in piecesOnBoardOpp)
            {
                if (item.baseType == "King")
                {
                    kingCoordsOpp = item.position;
                }
            }

            foreach (Piece oPiece in piecesOnBoardPreMove)
            {
                float distance_;
                float distanceX_ = Math.Abs(oPiece.position.x - kingCoordsOpp.x);
                float distanceY_ = Math.Abs(oPiece.position.y - kingCoordsOpp.y);
                distance_ = (float)Math.Sqrt(distanceX_ * distanceX_ + distanceY_ * distanceY_);
                originalDistances.Add(oPiece, distance_);
            }

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                coords kingCoords;
                kingCoords.x = 0;
                kingCoords.y = 0;

                foreach (Piece item in piecesOnBoard)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                bool inCheck = false;

                if (kingCoords.x != 0 && kingCoords.y != 0)
                {
                    inCheck = isGuarded(this, cloneState, this.color * -1, kingCoords);
                }

                float distance;
                float newDistance;

                if (inCheck == false)
                {
                    float distanceX = Math.Abs(coords.x - kingCoordsOpp.x);
                    float distanceY = Math.Abs(coords.y - kingCoordsOpp.y);
                    newDistance = (float)Math.Sqrt(distanceX * distanceX + distanceY * distanceY);
                    if (originalDistances.ContainsKey(piece))
                    {
                        distance = newDistance - originalDistances[piece];
                    }
                    else
                    {
                        distance = 100;
                    }
                    if (isGuarded(this, cloneState, this.color * -1, piece.position) == true)
                    {
                        distance += 0.01f;
                    }
                    if (isGuarded(this, cloneState, this.color, piece.position) == false)
                    {
                        distance += 0.01f;
                    }
                }
                else
                {
                    distance = 10000;
                }

                if (bestDistance >= distance)
                {
                    if (bestDistance > distance)
                    {
                        validMoves.Clear();
                    }

                    bestDistance = distance;
                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;
            }

            System.Random rand = new System.Random();

            if (validMoves.Count == 0)
            {
                return getRandomBotMove(this);
            }

            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 19)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Weighting Bot");

            Dictionary<NextMove, List<float>> valuesDict = new Dictionary<NextMove, List<float>>();
            if (turns == 0)
            {
                List<int> weights_ = new List<int>();
                int remainder = 100;
                for (int i = 1; i < 4; i++)
                {
                    System.Random random = new System.Random();
                    int weight = random.Next(remainder + 1);
                    weights_.Add(weight);
                    remainder -= weight;
                }
                weights_.Add(remainder);

                System.Random rnd = new System.Random();

                List<int> sortedList = weights_.OrderBy(_ => rnd.Next()).ToList();
                foreach (int sorted in sortedList)
                {
                    weights.Add(sorted);
                }

                /* testing 
                weights[0] = 0;
                weights[1] = 0;
                weights[2] = 100;
                weights[3] = 0;
                */
            }

            if (turnsSinceLastMsg == 5)
            {
                gameData.helper.addBotMessage("Valuing " + weights[0] + "% Control, " + weights[1] + "% Points, " + weights[2] + "% Aggression, " + weights[3] + "% Defence.");
                turnsSinceLastMsg = 0;
            }
            turnsSinceLastMsg += 1;

            Dictionary<Piece, float> originalDistances = new Dictionary<Piece, float>();

            List<Piece> piecesOnBoardPreMove = getPiecesOnBoardState(this.currentBoardState, this.color);
            List<Piece> piecesOnBoardOppPreMove = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

            coords kingCoordsOpp;
            kingCoordsOpp.x = 0;
            kingCoordsOpp.y = 0;

            foreach (Piece item in piecesOnBoardOppPreMove)
            {
                if (item.baseType == "King")
                {
                    kingCoordsOpp = item.position;
                }
            }

            foreach (Piece oPiece in piecesOnBoardPreMove)
            {
                float distance_;
                float distanceX_ = Math.Abs(oPiece.position.x - kingCoordsOpp.x);
                float distanceY_ = Math.Abs(oPiece.position.y - kingCoordsOpp.y);
                distance_ = (float)Math.Sqrt(distanceX_ * distanceX_ + distanceY_ * distanceY_);
                originalDistances.Add(oPiece, distance_);
            }

            List<float> pointsOnBoardPreMove = getPointsOnBoardState(this.currentBoardState, true);
            float botPointsPreMove = this.color == 1 ? pointsOnBoardPreMove[0] : pointsOnBoardPreMove[1];
            float oppPointsPreMove = this.color == -1 ? pointsOnBoardPreMove[0] : pointsOnBoardPreMove[1];
            float numGuardedPreMove = 0;
            foreach (Piece item in piecesOnBoardPreMove)
            {
                bool guarded = isGuardedT(this, this.currentBoardState, this.color, item.position);
                if (guarded == true)
                {
                    numGuardedPreMove += 1;
                }
            }

            float preMovePoints = botPointsPreMove - oppPointsPreMove;
            float preMoveBoardControl = boardControl(this, this.currentBoardState, this.color);

            Debug.Log("Board Control: " + boardControl(this, this.currentBoardState, this.color) + ".");
            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            var boardControlDict = new Dictionary<NextMove, float>();
            var pointsDict = new Dictionary<NextMove, float>();
            var kingDistanceDict = new Dictionary<NextMove, float>();
            var defenceDict = new Dictionary<NextMove, float>();
            var checkDict = new Dictionary<NextMove, bool>();

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                Piece king = isolatedGetKing(this.currentBoardState, this.color);
                bool inCheck = false;

                if (king != null)
                {
                    inCheck = isGuardedT(this, this.currentBoardState, this.color * -1, king.position);
                }

                float distance;
                float newDistance;

                float distanceX = Math.Abs(coords.x - kingCoordsOpp.x);
                float distanceY = Math.Abs(coords.y - kingCoordsOpp.y);
                newDistance = (float)Math.Sqrt(distanceX * distanceX + distanceY * distanceY);
                if (originalDistances.ContainsKey(piece))
                {
                    distance = newDistance - originalDistances[piece];
                }
                else
                {
                    distance = 100;
                }

                distance = distance * -1;

                List<Piece> piecesOnBoard = getPiecesOnBoardState(cloneState, this.color);

                float numGuarded = 0;
                foreach (Piece item in piecesOnBoard)
                {
                    bool guarded = isGuardedT(this, cloneState, this.color, item.position);
                    if (guarded == true)
                    {
                        numGuarded += 1;
                    }
                }

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;
                float bestOppMoveBoardControl = -1;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    float boardControlValue = boardControl(this, cloneState_, this.color);

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                        bestOppMoveBoardControl = boardControlValue;
                    }
                }

                pointsDict[nextMove] = bestOppMoveDiff;
                boardControlDict[nextMove] = bestOppMoveBoardControl;
                kingDistanceDict[nextMove] = distance;
                defenceDict[nextMove] = numGuarded;
                checkDict[nextMove] = inCheck;

                this.currentBoardState = originalBoardState;
            }

            float bestMoveValue = -1000;

            foreach (NextMove nextMove in allMoves)
            {
                List<float> values = new List<float>();

                /* board Control */
                float boardControlValue = new float();
                float boardControlMax = boardControlDict.Values.Max();
                float boardControlMin = boardControlDict.Values.Min();

                if (boardControlDict[nextMove] == preMoveBoardControl)
                {
                    boardControlValue = 0.5f;
                }
                else if (boardControlDict[nextMove] == boardControlMax)
                {
                    boardControlValue = 1;
                }
                else if (boardControlDict[nextMove] == boardControlMin)
                {
                    boardControlValue = 0;
                }
                else if (boardControlDict[nextMove] < boardControlMax && boardControlDict[nextMove] > preMoveBoardControl)
                {
                    float difference = boardControlDict[nextMove] - preMoveBoardControl;
                    float percent = difference / (boardControlMax - preMoveBoardControl);
                    boardControlValue = 0.5f + (percent * 0.5f);
                }
                else if (boardControlDict[nextMove] > boardControlMin && boardControlDict[nextMove] < preMoveBoardControl)
                {
                    float difference = preMoveBoardControl - boardControlDict[nextMove];
                    float percent = difference / (preMoveBoardControl - boardControlMin);
                    boardControlValue = 0.5f - (percent * 0.5f);
                }
                values.Add(boardControlValue);

                /* points */
                float pointsValue = new float();
                float pointsMax = pointsDict.Values.Max();
                float pointsMin = pointsDict.Values.Min();

                if (pointsDict[nextMove] == preMovePoints)
                {
                    pointsValue = 0.5f;
                }
                else if (pointsDict[nextMove] == pointsMax)
                {
                    pointsValue = 1;
                }
                else if (pointsDict[nextMove] == pointsMin)
                {
                    pointsValue = 0;
                }
                else if (pointsDict[nextMove] < pointsMax && pointsDict[nextMove] > preMovePoints)
                {
                    float difference = pointsDict[nextMove] - preMovePoints;
                    float percent = difference / (pointsMax - preMovePoints);
                    pointsValue = 0.5f + (percent * 0.5f);
                }
                else if (pointsDict[nextMove] > pointsMin && pointsDict[nextMove] < preMovePoints)
                {
                    float difference = preMovePoints - pointsDict[nextMove];
                    float percent = difference / (preMovePoints - pointsMin);
                    pointsValue = 0.5f - (percent * 0.5f);
                }

                values.Add(pointsValue);

                /* kingDistance */
                float kingDistanceValue = new float();
                float kingDistanceMax = kingDistanceDict.Values.Max();
                float kingDistanceMin = kingDistanceDict.Values.Min();

                if (kingDistanceDict[nextMove] == 0)
                {
                    kingDistanceValue = 0.5f;
                }
                else if (kingDistanceDict[nextMove] == kingDistanceMax)
                {
                    kingDistanceValue = 1;
                }
                else if (kingDistanceDict[nextMove] == kingDistanceMin)
                {
                    kingDistanceValue = 0;
                }
                else if (kingDistanceDict[nextMove] < kingDistanceMax && kingDistanceDict[nextMove] > 0)
                {
                    float difference = kingDistanceDict[nextMove] - 0;
                    float percent = difference / (kingDistanceMax - 0);
                    kingDistanceValue = 0.5f + (percent * 0.5f);
                }
                else if (kingDistanceDict[nextMove] > kingDistanceMin && kingDistanceDict[nextMove] < 0)
                {
                    float difference = 0 - kingDistanceDict[nextMove];
                    float percent = difference / (0 - kingDistanceMin);
                    kingDistanceValue = 0.5f - (percent * 0.5f);
                }
                values.Add(kingDistanceValue);

                /* Defence */
                float defenceValue = new float();
                float numGuardedMax = defenceDict.Values.Max();
                float numGuardedMin = defenceDict.Values.Min();

                if (defenceDict[nextMove] == numGuardedPreMove)
                {
                    defenceValue = 0.5f;
                }
                else if (defenceDict[nextMove] == numGuardedMax)
                {
                    defenceValue = 1;
                }
                else if (defenceDict[nextMove] == numGuardedMin)
                {
                    defenceValue = 0;
                }
                else if (defenceDict[nextMove] < numGuardedMax && defenceDict[nextMove] > numGuardedPreMove)
                {
                    float difference = defenceDict[nextMove] - numGuardedPreMove;
                    float percent = difference / (numGuardedMax - numGuardedPreMove);
                    defenceValue = 0.5f + (percent * 0.5f);
                }
                else if (defenceDict[nextMove] > numGuardedMin && defenceDict[nextMove] < numGuardedPreMove)
                {
                    float difference = numGuardedPreMove - defenceDict[nextMove];
                    float percent = difference / (numGuardedPreMove - numGuardedMin);
                    defenceValue = 0.5f - (percent * 0.5f);
                }
                values.Add(defenceValue);

                /* Final Move Value Calculation */

                float moveValue = 0;

                int count = 0;
                foreach (float value in values)
                {
                    int weight = weights[count];
                    float categoryValue = value * (weight * 0.01f);
                    moveValue += categoryValue;
                    count += 1;
                }

                if (checkDict[nextMove] == true)
                {
                    moveValue = -100;
                }

                values.Add(moveValue);
                valuesDict[nextMove] = values;

                if (moveValue >= bestMoveValue)
                {
                    if (moveValue > bestMoveValue)
                    {
                        validMoves.Clear();
                    }

                    bestMoveValue = moveValue;

                    validMoves.Add(nextMove);
                }

            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }

            turns += 1;

            List<float> catValues = valuesDict[move];

            Debug.Log("Category Scores: " + catValues[0] + " Board Control, " + catValues[1] + " Points, " + catValues[2] + " Aggression, " + catValues[3] + " Defence. " + catValues[4] + " Total.");

            return move;
        }

        else if (botIndex == 20)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Bot That Does Stuff");

            List<float> pointsOnBoardPreMove = getPointsOnBoardState(this.currentBoardState, true);
            float botPointsPreMove = this.color == 1 ? pointsOnBoardPreMove[0] : pointsOnBoardPreMove[1];
            float oppPointsPreMove = this.color == -1 ? pointsOnBoardPreMove[0] : pointsOnBoardPreMove[1];

            if (botPointsLastTurn != botPointsPreMove || oppPointsLastTurn != oppPointsPreMove)
            {
                movesWithoutCapture = 0;
            }
            else
            {
                movesWithoutCapture += 1;
            }

            botPointsLastTurn = botPointsPreMove;
            oppPointsLastTurn = oppPointsPreMove;

            Dictionary<Piece, coords> originalPositionsOpp = new Dictionary<Piece, coords>();

            List<Piece> oppPiecesPreMove = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

            foreach (Piece piece in oppPiecesPreMove)
            {
                originalPositionsOpp[piece] = piece.position;
            }

            float bestMoveDiff = -100000000000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                float moveAddOn = 0;
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                Piece king = null;

                float queenValue = 0;

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                        king = item;
                    }

                    if (item.baseType == "Queen")
                    {
                        queenValue += item.points;
                    }
                }

                if (kingPos.x == -1 || king == null)
                {
                    moveAddOn -= 100000;
                }

                /* Check for repetition */
                int numRepetitions = recentMoves.Count(x => x == nextMove);
                if (numRepetitions > 1)
                {
                    moveAddOn -= 8;
                }

                /* Avoid moving fragile pieces, especially fragile king */
                if (checkState(piece, PieceState.Fragile))
                {
                    if (piece.baseType == "King")
                    {
                        moveAddOn -= 100;
                    }
                    else
                    {
                        moveAddOn -= (piece.points * 0.5f);
                    }
                }

                /* Leave escape squares for king */
                if (king != null)
                {
                    List<coords> kingMoves = getIsolatedStatePieceMoves(king, this.currentBoardState, false);

                    if (kingMoves.Count < 2)
                    {
                        moveAddOn -= 15;
                    }
                }

                /* Push pawns if no good moves */
                if (piece.baseType == "Pawn")
                {
                    moveAddOn += 0.1f;
                }

                bool oppHasBomb = false;
                float oppQueenValue = 0;
                Piece oppKing = null;
                coords kingPosOpp = new coords(-1, -1);
                List<Piece> piecesOnBoardOpp = getPiecesOnBoardState(this.currentBoardState, this.color * -1);
                foreach (Piece item in piecesOnBoardOpp)
                {
                    if (item.baseType == "King")
                    {
                        oppKing = item;
                        kingPosOpp = item.position;

                        /* Reward freezing opponents king */
                        if (checkState(item, PieceState.Frozen))
                        {
                            moveAddOn += 50;
                        }
                    }

                    if (item.baseType == "Queen")
                    {
                        oppQueenValue += item.points;
                    }

                    if (item.collateralType >= 0)
                    {
                        oppHasBomb = true;
                    }

                    /* Revalue opponent oppressive pawn based on queen value */
                    if (checkState(item, PieceState.Oppressive))
                    {
                        moveAddOn += item.points;
                        moveAddOn -= queenValue;
                    }
                }

                /* Avoid unnecessary movement of one time king */
                if (piece.baseType == "King" && piece.points == -6)
                {
                    moveAddOn -= 50;
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);
                bool checkOpp = isGuarded(this, this.currentBoardState, this.color, kingPosOpp);

                /* Reward checks, especially if opponent has bad king */
                if (checkOpp)
                {
                    if (checkState(oppKing, PieceState.Fragile) || checkState(oppKing, PieceState.Delayed) || checkState(oppKing, PieceState.Depressed) || oppKing.points == -6 || oppKing.points == -8)
                    {
                        moveAddOn += 4;
                    }
                    else
                    {
                        moveAddOn += 1;
                    }
                }

                /* Reward moving pieces on top of opponents king (e.g. Jail Pieces) */
                if (isolatedGetPiecesOnCoordsBoardGrid(kingPosOpp.x, kingPosOpp.y, this.currentBoardState.boardGrid, false).Count > 1)
                {
                    moveAddOn += 50;
                }

                /* Reward turning heartbroken king to depressed king */
                if (oppKing != null)
                {
                    if (checkState(oppKing, PieceState.Heartbroken))
                    {
                        moveAddOn -= 15;
                    }
                }

                /* Penalize capturing electric pieces, especially with king */
                foreach (Piece oppPiece in originalPositionsOpp.Keys)
                {
                    if (checkState(oppPiece, PieceState.Electric))
                    {
                        if (originalPositionsOpp[oppPiece].x == coords.x && originalPositionsOpp[oppPiece].y == coords.y)
                        {
                            if (piece.baseType == "King")
                            {
                                moveAddOn -= 100;
                            }
                            else
                            {
                                moveAddOn -= piece.points * 0.5f;
                            }
                        }
                    }
                }

                foreach (Piece item in piecesOnBoard1)
                {

                    /* If opponent has any explosive pieces, move defusers next to king */
                    if (oppHasBomb == true)
                    {
                        if (checkState(item, PieceState.Defuser))
                        {
                            if (Math.Abs(item.position.x - kingPos.x) <= 1 && Math.Abs(item.position.y - kingPos.y) <= 1)
                            {
                                moveAddOn += 2;
                            }
                        }
                    }

                    /* Attack king adjacent squares with atomic & freeze bomb pieces */
                    if (item.collateralType == 0 || item.collateralType == 2)
                    {
                        List<Piece> targets = getAttacking(this, this.currentBoardState, this.color, item);

                        foreach (Piece target in targets)
                        {
                            if (Math.Abs(target.position.x - kingPosOpp.x) <= 1 && Math.Abs(target.position.y - kingPosOpp.y) <= 1)
                            {
                                moveAddOn += 2;
                            }
                        }
                    }

                    /* Penalize having pieces on the same square as dematerialized opponent pieces */
                    foreach (Piece pieceOC in piecesOnBoardOpp)
                    {
                        if (checkState(pieceOC, PieceState.Dematerialized))
                        {
                            if (pieceOC.position.x == item.position.x && pieceOC.position.y == item.position.y)
                            {
                                if (item.baseType == "King")
                                {
                                    moveAddOn -= 10000;
                                }
                                else
                                {
                                    moveAddOn -= item.points;
                                }
                            }
                        }
                    }

                    /* Penalize leaving infinite pieces on their starting squares */
                    if (item.lives == -1)
                    {
                        if (item.position.x == item.startSquare.x && item.position.y == item.startSquare.y)
                        {
                            moveAddOn -= 0.5f;
                        }
                    }

                    /* Penalize leaving pieces in places they can be captured by stacking pieces, especially stacking king */
                    List<Piece> guards = getGuards(this, this.currentBoardState, this.color * -1, item.position);

                    foreach (Piece guard in guards)
                    {
                        if (checkState(guard, PieceState.Stacking))
                        {
                            if (guard.baseType == "King")
                            {
                                moveAddOn -= (item.points * 10);
                            }
                            else
                            {
                                moveAddOn -= item.points;
                            }
                        }
                    }

                    /* Reward capturing pieces with stacking pieces */
                    if (checkState(item, PieceState.Stacking))
                    {
                        foreach (Piece oppPiece in originalPositionsOpp.Keys)
                        {
                            if (originalPositionsOpp[oppPiece].x == item.position.x && originalPositionsOpp[oppPiece].y == item.position.y)
                            {
                                if (item.baseType == "King")
                                {
                                    moveAddOn += (oppPiece.points * 10);
                                }
                                else
                                {
                                    moveAddOn += oppPiece.points;
                                }
                            }
                        }
                    }

                    /* Move electric pieces next to opponents king */
                    if (oppKing != null)
                    {
                        if (checkState(item, PieceState.Electric) || oppKing.collateralType == 0)
                        {
                            if (Math.Abs(item.position.x - kingPosOpp.x) <= 1 && Math.Abs(item.position.y - kingPosOpp.y) <= 1)
                            {
                                moveAddOn += 4;
                            }
                        }
                    }

                    /* Move landmine pieces next to opponents king */
                    if (item.collateralType == 1)
                    {
                        if (Math.Abs(item.position.x - kingPosOpp.x) <= 1 && Math.Abs(item.position.y - kingPosOpp.y) <= 1)
                        {
                            moveAddOn += 50;
                        }
                    }
                }

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                if (oppKing != null)
                {
                    if (checkIfStalemate(this.currentBoardState, this.color * -1))
                    {
                        /* if opponent is in check it's checkmate, otherwise it's stalemate */
                        if (checkOpp)
                        {
                            moveAddOn += 5000;
                        }
                        else
                        {
                            moveAddOn -= 100;
                        }
                    }
                }

                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    float moveAddOn_ = 0;
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    Piece king_ = isolatedGetKing(this.currentBoardState, this.color);

                    /* Avoid moves that allow opponent to... */
                    if (king_ != null)
                    {
                        /* checkmate */
                        bool inCheckAfterOppMove = isGuarded(this, this.currentBoardState, this.color * -1, king_.position);

                        if (!inCheck && inCheckAfterOppMove)
                        {
                            if (checkIfStalemate(this.currentBoardState, this.color))
                            {
                                moveAddOn_ -= 5000;
                            }
                        }

                        /* jail the king */
                        if (checkState(king_, PieceState.Jailed))
                        {
                            moveAddOn_ -= 100;
                        }

                        /* make the king depressed */
                        if (checkState(king_, PieceState.Heartbroken))
                        {
                            moveAddOn_ += 15;
                        }

                        /* freeze the king */
                        if (checkState(king_, PieceState.Frozen))
                        {
                            moveAddOn_ -= 50;
                        }

                        /* put the king in check (only for bad kings) */
                        if (king_.points <= -3)
                        {
                            if (inCheckAfterOppMove == true)
                            {
                                moveAddOn_ -= 5;
                            }
                        }

                        List<Piece> oppPiecesAfterOppMove = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

                        foreach (Piece oppPiece in oppPiecesAfterOppMove)
                        {
                            /* move landmine pieces next to king */
                            if (oppPiece.collateralType == 1)
                            {
                                if (Math.Abs(oppPiece.position.x - king_.position.x) <= 1 && Math.Abs(oppPiece.position.y - king_.position.y) <= 1)
                                {
                                    moveAddOn_ -= 15;
                                }
                            }

                            /* move Medusa next to king */
                            if (checkState(oppPiece, PieceState.Medusa))
                            {
                                if (Math.Abs(oppPiece.position.x - king_.position.x) <= 1 && Math.Abs(oppPiece.position.y - king_.position.y) <= 1)
                                {
                                    moveAddOn_ -= 25;
                                }
                            }
                        }
                    }


                    List<Piece> piecesOnBoardAfterOppMove = getPiecesOnBoardState(this.currentBoardState, this.color);

                    /* Revalue oppressive pawn based on opponent queen value */
                    foreach (Piece item in piecesOnBoardAfterOppMove)
                    {
                        if (checkState(item, PieceState.Oppressive))
                        {
                            moveAddOn_ -= item.points;
                            moveAddOn_ += oppQueenValue;
                        }
                    }


                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -100000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        botPoints += moveAddOn;
                        botPoints += moveAddOn_;

                        if (movesWithoutCapture >= 20)
                        {
                            oppPoints *= 100;
                        }

                        if (inCheck == true)
                        {
                            botPoints -= 1000000;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff > bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }

            if (recentMoves.Count >= 5)
            {
                recentMoves.RemoveAt(0);
            }

            recentMoves.Add(move);

            return move;
        }

        else if (botIndex == 21)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Inequality Bot");

            List<Piece> piecesOnBoard = getPiecesOnBoardState(this.currentBoardState, this.color);

            foreach (Piece piece_ in piecesOnBoard)
            {
                if (numMoves.ContainsKey(piece_.name) == false)
                {
                    numMoves.Add(piece_.name, 0);
                }
            }

            float bestMoveDiff = -100000000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;
                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                BoardState originalBoardState = this.currentBoardState;

                BoardState cloneState;
                if (moveType == "move")
                {
                    cloneState = simulatePieceMove(this, this.currentBoardState, piece, coords);
                }
                else
                {
                    cloneState = simulatePieceAbility(this, this.currentBoardState, nextMove.ability);
                }
                this.currentBoardState = cloneState;

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, cloneState, this.color * -1);

                NextMove bestOppNextMove;
                float bestOppMoveDiff = +1000;

                List<Piece> piecesOnBoard_ = getPiecesOnBoardState(cloneState, this.color);

                coords kingCoords;
                kingCoords.x = 0;
                kingCoords.y = 0;

                foreach (Piece item in piecesOnBoard_)
                {
                    if (item.baseType == "King")
                    {
                        kingCoords = item.position;
                    }
                }

                bool inCheck = false;

                if (kingCoords.x != 0 && kingCoords.y != 0)
                {
                    inCheck = isGuarded(this, cloneState, this.color * -1, kingCoords);
                }

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    BoardState originalBoardState_ = this.currentBoardState;
                    BoardState cloneState_;
                    if (moveTypeOpp == "move")
                    {
                        cloneState_ = simulatePieceMove(this, this.currentBoardState, pieceOpp, coordsOpp);
                    }
                    else
                    {
                        cloneState_ = simulatePieceAbility(this, this.currentBoardState, nextMoveOpp.ability);
                    }
                    this.currentBoardState = originalBoardState_;

                    List<float> pointsOnBoard = getPointsOnBoardState(cloneState_, true);
                    float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                    float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                    if (piece.baseType != "King")
                    {
                        botPoints += numMoves[piece.name] * 100;
                    }

                    if (inCheck == true)
                    {
                        botPoints -= 10000;
                    }

                    float diff = botPoints - oppPoints;
                    if (diff < bestOppMoveDiff)
                    {
                        bestOppMoveDiff = diff;
                        bestOppNextMove = nextMoveOpp;
                    }
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;

                    validMoves.Add(nextMove);
                }

                this.currentBoardState = originalBoardState;

            }

            if (validMoves.Count == 0)
            {
                validMoves = allMoves;
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];
            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
                numMoves[move.move.p.name] += 1;
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
                numMoves[move.ability.piece.name] += 1;
            }

            return move;
        }

        else if (botIndex == 22)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Self Absorbed Bot");

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                float bestOppMoveDiff = -1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff < bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 23)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Nearsighted Bot");

            if (firstTurn)
            {
                System.Random rand1 = new System.Random();
                sightDist = rand1.Next(1, 4);
                firstTurn = false;
            }

            List<coords> hiddenSquares = new List<coords>();
            List<Piece> piecesPreMove = getPiecesOnBoardState(this.currentBoardState, this.color);

            for (int x = 1; x < 9; x++)
            {
                for (int y = 1; y < 9; y++)
                {
                    bool squareSeen = false;
                    foreach (Piece piece1 in piecesPreMove)
                    {
                        if (Math.Abs(piece1.position.x - x) <= sightDist && Math.Abs(piece1.position.y - y) <= sightDist)
                        {
                            squareSeen = true;
                        }
                    }

                    if (squareSeen == false)
                    {
                        coords unseen = new coords(x, y);
                        hiddenSquares.Add(unseen);
                    }
                }
            }

            foreach (coords square in hiddenSquares)
            {

                int x = square.x;
                int y = square.y;

                highlightSquare(findSquare(x, y), Color.black);

                this.currentBoardState.boardGrid[x - 1, y - 1].Clear();

                /*
                foreach (Piece piece in this.currentBoardState.boardGrid[x, y])
                {
                    piece.points = 0;
                }
                */
            }

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff > bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 24)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Farsighted Bot");

            if (firstTurn)
            {
                System.Random rand1 = new System.Random();
                sightDist = rand1.Next(4, 7);
                firstTurn = false;
            }

            List<coords> hiddenSquares = new List<coords>();
            List<Piece> piecesPreMove = getPiecesOnBoardState(this.currentBoardState, this.color);

            for (int x = 1; x < 9; x++)
            {
                for (int y = 1; y < 9; y++)
                {
                    bool squareSeen = false;
                    foreach (Piece piece1 in piecesPreMove)
                    {
                        if (Math.Abs(piece1.position.x - x) > sightDist || Math.Abs(piece1.position.y - y) > sightDist)
                        {
                            squareSeen = true;
                        }

                        if (piece1.position.x == x && piece1.position.y == y)
                        {
                            squareSeen = true;
                        }
                    }

                    if (squareSeen == false)
                    {
                        coords unseen = new coords(x, y);
                        hiddenSquares.Add(unseen);
                    }
                }
            }

            foreach (coords square in hiddenSquares)
            {

                int x = square.x;
                int y = square.y;

                highlightSquare(findSquare(x, y), Color.black);

                this.currentBoardState.boardGrid[x - 1, y - 1].Clear();

                /*
                foreach (Piece piece in this.currentBoardState.boardGrid[x, y])
                {
                    piece.points = 0;
                }
                */
            }

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff > bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }

        else if (botIndex == 25)
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects ChatterBot");

            string message = "";

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuarded(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);
                List<NextMove> validOppMoves = new List<NextMove>();

                float bestOppMoveDiff = -1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = +1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        float diff = oppPoints - botPoints;
                        if (diff < bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestMoveDiff2 >= bestOppMoveDiff)
                    {
                        if (bestMoveDiff2 > bestOppMoveDiff)
                        {
                            validOppMoves.Clear();
                        }
                        bestOppMoveDiff = bestMoveDiff2;
                        validOppMoves.Add(nextMoveOpp);
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                float bestOppMoveDiff2 = +1000;

                foreach (NextMove nextMoveOpp in validOppMoves)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff3 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff3)
                        {
                            bestMoveDiff3 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff2 > bestMoveDiff3)
                    {
                        bestOppMoveDiff2 = bestMoveDiff3;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff2 >= bestMoveDiff)
                {
                    if (bestOppMoveDiff2 > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff2;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }

            var nextMoveVars = getNextMoveVars(move);
            Piece piece4 = nextMoveVars.piece;
            coords coords4 = nextMoveVars.coords;
            string moveType4 = nextMoveVars.moveType;

            UndoMove undoAft;

            if (moveType4 == "move")
            {
                undoAft = undo_simulatePieceMove(this.currentBoardState, piece4, new coords(coords4.x, coords4.y));
            }
            else
            {
                undoAft = undo_simulatePieceAbility(this.currentBoardState, move.ability);
            }

            List<Piece> piecesAfterMove = getPiecesOnBoardState(this.currentBoardState, this.color);

            System.Random rand4 = new System.Random();

            int numWords = 0;

            if (piecesAfterMove.Count >= 8)
            {
                numWords = rand4.Next(8);
            }
            else
            {
                numWords = rand4.Next(piecesAfterMove.Count);
            }

            int count = 0;
            foreach (Piece pieceA in piecesAfterMove)
            {
                if (count <= numWords)
                {
                    System.Random rand2 = new System.Random();
                    int rndIdx2 = rand2.Next(words.Count);
                    message += words[rndIdx2];
                    if (count < numWords)
                    {
                        message += " ";
                    }
                    else if (count == numWords)
                    {
                        message += ".";
                    }
                }
                count += 1;
            }

            gameData.helper.addBotMessage("ChatterBot: \"" + message + "\"");

            undoMove(undoAft, this.currentBoardState);

            return move;
        }

        else
        {
            gameData.helper.addBotMessage("Bots Ltd. Selects Bot of War");

            List<coords> hiddenSquares = new List<coords>();
            List<Piece> piecesOnBoard_ = getPiecesOnBoardState(this.currentBoardState, this.color);
            List<Piece> piecesOnBoardOpp_ = getPiecesOnBoardState(this.currentBoardState, this.color * -1);

            /* create list of unseen squares */
            for (int x = 1; x < 9; x++)
            {
                for (int y = 1; y < 9; y++)
                {
                    coords cords = new coords(x, y);
                    hiddenSquares.Add(cords);
                    bool colorOnSquare = false;
                    foreach (Piece piece in piecesOnBoard_)
                    {
                        if (piece.position.x == cords.x && piece.position.y == cords.y)
                        {
                            colorOnSquare = true;
                        }
                    }

                    if (colorOnSquare == true || isGuardedBOW(this, this.currentBoardState, this.color, cords))
                    {
                        hiddenSquares.Remove(cords);
                    }
                }
            }

            /* highlight and remove opp pieces from unseen squares */
            foreach (coords square in hiddenSquares)
            {

                int x = square.x;
                int y = square.y;

                highlightSquare(findSquare(x, y), Color.gray);

                this.currentBoardState.boardGrid[x - 1, y - 1].Clear();

            }

            foreach (Piece piece1_ in piecesOnBoardOpp_)
            {
                /* add opp pieces back to the boardgrid in positions they were last seen */
                if (hiddenSquares.Contains(piece1_.position))
                {
                    if (oppPiecePositions.ContainsKey(piece1_.name))
                    {
                        if (hiddenSquares.Contains(oppPiecePositions[piece1_.name]) == false)
                        {
                            oppPiecePositions.Remove(piece1_.name);
                        }
                        else
                        {
                            this.currentBoardState.boardGrid[oppPiecePositions[piece1_.name].x - 1, oppPiecePositions[piece1_.name].y - 1].Add(piece1_);
                        }
                    }
                }

                /* update positions for pieces you can see */
                else
                {
                    oppPiecePositions[piece1_.name] = piece1_.position;
                }
            }

            List<string> deadPieces = new List<string>();
            foreach (string name in oppPiecePositions.Keys)
            {
                bool dead = true;
                foreach (Piece piece in piecesOnBoardOpp_)
                {
                    if (piece.name == name)
                    {
                        dead = false;
                    }
                }

                if (dead)
                {
                    deadPieces.Add(name);
                }
            }

            foreach (string deadPiece in deadPieces)
            {
                oppPiecePositions.Remove(deadPiece);
            }

            List<coords> oppPosList2 = oppPiecePositions.Values.ToList();

            foreach (coords pos in oppPosList2)
            {

                int x = pos.x;
                int y = pos.y;

                highlightSquare(findSquare(x, y), Color.brown);

            }

            float bestMoveDiff = -1000;
            List<NextMove> validMoves = new List<NextMove>();
            List<NextMove> allMoves = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

            foreach (NextMove nextMove in allMoves)
            {
                Piece piece;
                coords coords;
                string moveType = nextMove.moveType;

                if (moveType == "move")
                {
                    Move mv = nextMove.move;

                    piece = mv.p;
                    coords = mv.coords;
                }
                else
                {
                    PieceAbility pa = nextMove.ability;

                    piece = pa.piece;
                    coords = pa.coords;
                }

                UndoMove undo;

                if (moveType == "move")
                {
                    undo = undo_simulatePieceMove(this.currentBoardState, piece, new coords(coords.x, coords.y));
                }
                else
                {
                    undo = undo_simulatePieceAbility(this.currentBoardState, nextMove.ability);
                }

                coords kingPos = new coords(-1, -1);
                List<Piece> piecesOnBoard1 = getPiecesOnBoardState(this.currentBoardState, this.color);
                foreach (Piece item in piecesOnBoard1)
                {
                    if (item.baseType == "King")
                    {
                        kingPos = item.position;
                    }
                }

                bool inCheck = isGuardedBOW(this, this.currentBoardState, this.color * -1, kingPos);

                List<NextMove> allMovesOpp = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color * -1);

                float bestOppMoveDiff = +1000;

                foreach (NextMove nextMoveOpp in allMovesOpp)
                {
                    Piece pieceOpp;
                    coords coordsOpp;

                    string moveTypeOpp = nextMoveOpp.moveType;

                    if (moveTypeOpp == "move")
                    {
                        Move mv = nextMoveOpp.move;

                        pieceOpp = mv.p;
                        coordsOpp = mv.coords;
                    }
                    else
                    {
                        PieceAbility pa = nextMoveOpp.ability;

                        pieceOpp = pa.piece;
                        coordsOpp = pa.coords;
                    }

                    UndoMove undo_ = null;

                    if (moveTypeOpp == "move")
                    {
                        undo_ = undo_simulatePieceMove(this.currentBoardState, pieceOpp, new coords(coordsOpp.x, coordsOpp.y));
                    }
                    else
                    {
                        undo_ = undo_simulatePieceAbility(this.currentBoardState, nextMoveOpp.ability);
                    }

                    List<NextMove> allMoves2 = getAllPossibleBotMovesAndAbilities(this, this.currentBoardState, this.color);

                    float bestMoveDiff2 = -1000;

                    foreach (NextMove nextMove2 in allMoves2)
                    {
                        Piece piece2;
                        coords coords2;
                        string moveType2 = nextMove2.moveType;

                        if (moveType2 == "move")
                        {
                            Move mv2 = nextMove2.move;

                            piece2 = mv2.p;
                            coords2 = mv2.coords;
                        }
                        else
                        {
                            PieceAbility pa2 = nextMove2.ability;

                            piece2 = pa2.piece;
                            coords2 = pa2.coords;
                        }

                        UndoMove undo2 = null;

                        if (moveType2 == "move")
                        {
                            undo2 = undo_simulatePieceMove(this.currentBoardState, piece2, new coords(coords2.x, coords2.y));
                        }
                        else
                        {
                            undo2 = undo_simulatePieceAbility(this.currentBoardState, nextMove2.ability);
                        }

                        List<float> pointsOnBoard = getPointsOnBoardState(this.currentBoardState, true);
                        float botPoints = this.color == 1 ? pointsOnBoard[0] : pointsOnBoard[1];
                        float oppPoints = this.color == -1 ? pointsOnBoard[0] : pointsOnBoard[1];

                        if (inCheck == true)
                        {
                            botPoints -= 100;
                        }

                        float diff = botPoints - oppPoints;
                        if (diff > bestMoveDiff2)
                        {
                            bestMoveDiff2 = diff;
                        }

                        undoMove(undo2, this.currentBoardState);

                    }

                    if (bestOppMoveDiff > bestMoveDiff2)
                    {
                        bestOppMoveDiff = bestMoveDiff2;
                    }

                    undoMove(undo_, this.currentBoardState);
                }

                if (bestOppMoveDiff >= bestMoveDiff)
                {
                    if (bestOppMoveDiff > bestMoveDiff)
                    {
                        validMoves.Clear();
                    }

                    bestMoveDiff = bestOppMoveDiff;
                    validMoves.Add(nextMove);
                }

                undoMove(undo, this.currentBoardState);
            }

            System.Random rand = new System.Random();
            int rndIdx = rand.Next(validMoves.Count);

            NextMove move = validMoves[rndIdx];

            if (move.moveType == "move")
            {
                move.move.p = getOriginalPieceFromClone(move.move.p);
            }
            else
            {
                move.ability.piece = getOriginalPieceFromClone(move.ability.piece);
            }
            return move;
        }
    }
}

	