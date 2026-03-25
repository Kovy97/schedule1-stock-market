using System;
using System.Collections.Generic;

namespace StockMarketMod;

public static class NewsDatabase
{
	private static readonly Random _rng = new Random();

	private static readonly NewsEvent[] HYL_News = new NewsEvent[35]
	{
		new NewsEvent("Hyland Chemicals receives FDA approval for revolutionary compound", NewsImpact.VeryBullish, 12),
		new NewsEvent("Hyland Chemicals awarded $50M government defense contract", NewsImpact.VeryBullish, 10),
		new NewsEvent("Breakthrough: Hyland discovers high-yield synthesis method", NewsImpact.VeryBullish, 8),
		new NewsEvent("Hyland Chemicals merges with PharmaCorp in $200M deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("Hyland's new patent portfolio valued at $80M", NewsImpact.VeryBullish, 10),
		new NewsEvent("Hyland Chemicals reports record Q3 revenue, up 40%", NewsImpact.Bullish, 8),
		new NewsEvent("Hyland expands production facility, doubling capacity", NewsImpact.Bullish),
		new NewsEvent("New Hyland partnership with university research lab announced", NewsImpact.Bullish),
		new NewsEvent("Hyland Chemicals wins industry innovation award", NewsImpact.Bullish, 4),
		new NewsEvent("Analyst upgrades HYL to 'Strong Buy'", NewsImpact.Bullish),
		new NewsEvent("Hyland secures exclusive supply deal with major distributor", NewsImpact.Bullish, 8),
		new NewsEvent("Hyland's new product line exceeds sales expectations", NewsImpact.Bullish),
		new NewsEvent("Institutional investors increase HYL holdings by 15%", NewsImpact.Bullish, 5),
		new NewsEvent("Hyland Chemicals hires top industry talent as VP of R&D", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Hyland reports stable earnings, slight beat on expectations", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Hyland opens new regional office in Northville", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HYL included in Chemical Industry Index", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Hyland announces small dividend increase", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Hyland Chemicals faces minor supply chain delays", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Hyland's Q2 earnings slightly below expectations", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Minor workplace safety incident at Hyland facility", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Analyst downgrades HYL from 'Buy' to 'Hold'", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Hyland loses mid-tier supply contract", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Hyland Chemicals under EPA investigation for emissions", NewsImpact.Bearish, 8),
		new NewsEvent("Key Hyland patent expires, competitors entering market", NewsImpact.Bearish, 10),
		new NewsEvent("Hyland reports 25% revenue decline in latest quarter", NewsImpact.Bearish, 8),
		new NewsEvent("Major client drops Hyland as supplier", NewsImpact.Bearish),
		new NewsEvent("Hyland recalls contaminated batch, production halted", NewsImpact.Bearish, 8),
		new NewsEvent("CFO of Hyland Chemicals resigns unexpectedly", NewsImpact.Bearish),
		new NewsEvent("Hyland faces class action lawsuit over product defects", NewsImpact.Bearish, 8),
		new NewsEvent("BREAKING: Hyland Chemicals CEO arrested for fraud", NewsImpact.VeryBearish, 11),
		new NewsEvent("Hyland lab explosion causes major environmental spill", NewsImpact.VeryBearish, 12),
		new NewsEvent("DEA raids Hyland Chemicals warehouse, operations frozen", NewsImpact.VeryBearish, 12),
		new NewsEvent("Hyland Chemicals files for Chapter 11 bankruptcy protection", NewsImpact.VeryBearish, 12),
		new NewsEvent("Whistleblower reveals Hyland falsified safety data for years", NewsImpact.VeryBearish, 11)
	};

	private static readonly NewsEvent[] MCR_News = new NewsEvent[32]
	{
		new NewsEvent("Motel Corp acquires 50 properties in landmark $100M deal", NewsImpact.VeryBullish, 12),
		new NewsEvent("Motel Corp signs exclusive tourism board partnership", NewsImpact.VeryBullish, 10),
		new NewsEvent("MCR portfolio value skyrockets as property market booms", NewsImpact.VeryBullish, 10),
		new NewsEvent("Motel Corp expands into luxury resort segment", NewsImpact.VeryBullish, 8),
		new NewsEvent("Major hotel chain offers buyout bid for Motel Corp", NewsImpact.VeryBullish, 14),
		new NewsEvent("Motel Corp reports 95% occupancy rate, all-time high", NewsImpact.Bullish),
		new NewsEvent("Motel Corp opens 5 new locations along highway corridor", NewsImpact.Bullish),
		new NewsEvent("MCR property values increase 20% year-over-year", NewsImpact.Bullish, 8),
		new NewsEvent("Motel Corp renovation program increases revenue per room", NewsImpact.Bullish, 5),
		new NewsEvent("Analyst: MCR is 'most undervalued REIT in the market'", NewsImpact.Bullish),
		new NewsEvent("Motel Corp wins Best Budget Accommodation award", NewsImpact.Bullish, 4),
		new NewsEvent("MCR announces share buyback program", NewsImpact.Bullish),
		new NewsEvent("Motel Corp secures favorable refinancing deal", NewsImpact.Bullish, 5),
		new NewsEvent("Motel Corp app downloads surpass 100K milestone", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MCR reports stable quarterly earnings", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Motel Corp adds EV charging stations to 20 locations", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("New MCR loyalty program showing early adoption success", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Motel Corp faces rising maintenance costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Seasonal travel dip impacts MCR Q1 bookings", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Minor health code violations at 3 MCR locations", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MCR tenant dispute leads to temporary closure of one site", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Motel Corp loses major franchise agreement", NewsImpact.Bearish, 8),
		new NewsEvent("Fire damages Motel Corp flagship property", NewsImpact.Bearish),
		new NewsEvent("MCR property values drop 15% in market correction", NewsImpact.Bearish, 10),
		new NewsEvent("Motel Corp faces $5M lawsuit from former guests", NewsImpact.Bearish),
		new NewsEvent("City rezoning threatens 8 MCR properties", NewsImpact.Bearish, 8),
		new NewsEvent("Motel Corp's biggest investor dumps 30% of holdings", NewsImpact.Bearish, 8),
		new NewsEvent("BREAKING: Motel Corp properties linked to criminal operations", NewsImpact.VeryBearish, 11),
		new NewsEvent("Motel Corp CEO embezzlement scandal rocks company", NewsImpact.VeryBearish, 12),
		new NewsEvent("Multiple Motel Corp properties condemned by health dept", NewsImpact.VeryBearish, 10),
		new NewsEvent("Motel Corp defaults on $30M loan, creditors circle", NewsImpact.VeryBearish, 12),
		new NewsEvent("FBI investigation reveals Motel Corp used for money laundering", NewsImpact.VeryBearish, 12)
	};

	private static readonly NewsEvent[] BLU_News = new NewsEvent[32]
	{
		new NewsEvent("Bleuball Luxury signs deal with A-list celebrity brand ambassador", NewsImpact.VeryBullish, 10),
		new NewsEvent("Bleuball acquired by international luxury conglomerate for premium", NewsImpact.VeryBullish, 14),
		new NewsEvent("Bleuball opens flagship store on 5th Avenue to massive crowds", NewsImpact.VeryBullish, 10),
		new NewsEvent("Bleuball's new fragrance line sells out globally in 48 hours", NewsImpact.VeryBullish, 8),
		new NewsEvent("Bleuball Luxury IPO secondary offering oversubscribed 5x", NewsImpact.VeryBullish, 10),
		new NewsEvent("Bleuball Luxury reports 60% profit margin, industry-leading", NewsImpact.Bullish, 8),
		new NewsEvent("Bleuball expands to Asian markets with 10 new boutiques", NewsImpact.Bullish, 8),
		new NewsEvent("BLU named #1 luxury brand by consumer survey", NewsImpact.Bullish),
		new NewsEvent("Bleuball holiday collection pre-orders break records", NewsImpact.Bullish),
		new NewsEvent("Bleuball partners with top fashion house for limited collab", NewsImpact.Bullish, 5),
		new NewsEvent("Bleuball online sales surge 80% after platform redesign", NewsImpact.Bullish),
		new NewsEvent("Wealthy investors flock to BLU as safe-haven luxury play", NewsImpact.Bullish),
		new NewsEvent("Bleuball's vintage collection appreciated 200% at auction", NewsImpact.Bullish, 4),
		new NewsEvent("Bleuball hires renowned designer as creative director", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BLU opens pop-up store at exclusive charity gala", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Bleuball's sustainability initiative wins industry praise", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Bleuball mentioned favorably in major fashion magazine", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("Bleuball's latest collection receives mixed reviews", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BLU faces minor trademark dispute in European market", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Bleuball's same-store sales growth slows to 2%", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Bleuball supply chain disruption delays spring launch", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Bleuball Luxury caught using fake materials in products", NewsImpact.Bearish, 10),
		new NewsEvent("Celebrity ambassador drops Bleuball over controversy", NewsImpact.Bearish),
		new NewsEvent("Bleuball's creative director quits amid internal conflict", NewsImpact.Bearish),
		new NewsEvent("Counterfeit Bleuball goods flood market, brand trust damaged", NewsImpact.Bearish, 8),
		new NewsEvent("BLU stock downgraded as luxury spending cools", NewsImpact.Bearish),
		new NewsEvent("Bleuball closes 15 underperforming stores worldwide", NewsImpact.Bearish, 8),
		new NewsEvent("BREAKING: Bleuball CEO involved in massive tax evasion scheme", NewsImpact.VeryBearish, 11),
		new NewsEvent("Bleuball factory workers strike over exploitation claims", NewsImpact.VeryBearish, 10),
		new NewsEvent("Bleuball products found to contain harmful chemicals, mass recall", NewsImpact.VeryBearish, 12),
		new NewsEvent("Luxury market crash wipes 40% off Bleuball's market cap", NewsImpact.VeryBearish, 12),
		new NewsEvent("Bleuball executives arrested in insider trading probe", NewsImpact.VeryBearish, 11)
	};

	private static readonly NewsEvent[] GRN_News = new NewsEvent[32]
	{
		new NewsEvent("Green Thumb patents high-yield grow method, revenue to triple", NewsImpact.VeryBullish, 12),
		new NewsEvent("Green Thumb secures exclusive government agriculture grant", NewsImpact.VeryBullish, 10),
		new NewsEvent("GRN merges with major seed distributor in synergy deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("Green Thumb's new strain wins top prize at agricultural expo", NewsImpact.VeryBullish, 8),
		new NewsEvent("Legalization wave opens massive new markets for Green Thumb", NewsImpact.VeryBullish, 16),
		new NewsEvent("Green Thumb reports bumper harvest, record yield per acre", NewsImpact.Bullish),
		new NewsEvent("GRN expands greenhouse operations by 300%", NewsImpact.Bullish, 8),
		new NewsEvent("Green Thumb signs supply deal with national retail chain", NewsImpact.Bullish, 8),
		new NewsEvent("Green Thumb's organic certification boosts premium pricing", NewsImpact.Bullish),
		new NewsEvent("Analyst: GRN positioned for explosive growth in 2026", NewsImpact.Bullish, 5),
		new NewsEvent("Green Thumb automation upgrades cut costs by 30%", NewsImpact.Bullish),
		new NewsEvent("Green Thumb exports surge as international demand grows", NewsImpact.Bullish),
		new NewsEvent("GRN soil technology patent generates licensing revenue", NewsImpact.Bullish, 5),
		new NewsEvent("Green Thumb hires experienced operations manager", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GRN featured in sustainable farming documentary", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Green Thumb opens farm-to-table retail outlet", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Small yield improvement reported at Green Thumb test plots", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("Unseasonable weather affects Green Thumb Q2 harvest", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("GRN faces minor pest infestation at one facility", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Green Thumb's water costs rise due to drought conditions", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Green Thumb loses small distribution contract", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Green Thumb's entire crop contaminated, season write-off", NewsImpact.Bearish, 10),
		new NewsEvent("GRN faces regulatory crackdown on growing practices", NewsImpact.Bearish, 8),
		new NewsEvent("Major drought destroys 60% of Green Thumb harvest", NewsImpact.Bearish, 8),
		new NewsEvent("Green Thumb greenhouse fire causes $2M in damages", NewsImpact.Bearish),
		new NewsEvent("Green Thumb caught violating environmental regulations", NewsImpact.Bearish, 8),
		new NewsEvent("Competitor undercuts Green Thumb prices by 40%", NewsImpact.Bearish),
		new NewsEvent("BREAKING: Green Thumb CEO arrested for illegal cultivation", NewsImpact.VeryBearish, 12),
		new NewsEvent("DEA seizes Green Thumb operations, all facilities shut down", NewsImpact.VeryBearish, 12),
		new NewsEvent("Green Thumb found guilty of selling contaminated products", NewsImpact.VeryBearish, 11),
		new NewsEvent("Massive Green Thumb Ponzi scheme exposed, investors defrauded", NewsImpact.VeryBearish, 12),
		new NewsEvent("Green Thumb loses all organic certifications after audit", NewsImpact.VeryBearish, 10)
	};

	private static readonly NewsEvent[] NVD_News = new NewsEvent[32]
	{
		new NewsEvent("Northville Dev wins $150M city redevelopment mega-contract", NewsImpact.VeryBullish, 14),
		new NewsEvent("NVD merges with construction giant, creating industry leader", NewsImpact.VeryBullish, 12),
		new NewsEvent("Northville Dev's smart city project attracts $80M in investment", NewsImpact.VeryBullish, 10),
		new NewsEvent("Government names Northville Dev as preferred infrastructure partner", NewsImpact.VeryBullish, 12),
		new NewsEvent("Northville Dev IPO secondary raises $60M, massively oversubscribed", NewsImpact.VeryBullish, 8),
		new NewsEvent("Northville Dev completes landmark project ahead of schedule", NewsImpact.Bullish),
		new NewsEvent("NVD property portfolio valued at all-time high", NewsImpact.Bullish, 8),
		new NewsEvent("Northville Dev wins 3 new residential development contracts", NewsImpact.Bullish),
		new NewsEvent("Analyst upgrades NVD: 'Best-in-class developer'", NewsImpact.Bullish, 5),
		new NewsEvent("Northville Dev's commercial tenants report 100% occupancy", NewsImpact.Bullish),
		new NewsEvent("NVD profit margins expand as material costs decline", NewsImpact.Bullish),
		new NewsEvent("Northville Dev announces premium waterfront project", NewsImpact.Bullish, 8),
		new NewsEvent("NVD dividend raised for 5th consecutive quarter", NewsImpact.Bullish, 4),
		new NewsEvent("Northville Dev breaks ground on new community center", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("NVD receives green building certification for 3 projects", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Northville Dev hires award-winning architect", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("NVD sells one property above asking price", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("Northville Dev faces minor permit delays on new project", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("NVD construction costs rise 5% due to material shortage", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("One Northville Dev project receives mixed community feedback", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("NVD tenant defaults on lease at commercial property", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Northville Dev project collapses, $10M loss expected", NewsImpact.Bearish, 10),
		new NewsEvent("NVD faces lawsuit over construction defects", NewsImpact.Bearish, 8),
		new NewsEvent("City denies Northville Dev's major zoning application", NewsImpact.Bearish, 8),
		new NewsEvent("Northville Dev's flagship building fails safety inspection", NewsImpact.Bearish),
		new NewsEvent("Key NVD investor exits position, sells 2M shares", NewsImpact.Bearish),
		new NewsEvent("Rising interest rates crush demand for NVD properties", NewsImpact.Bearish, 8),
		new NewsEvent("BREAKING: Northville Dev building collapse, casualties reported", NewsImpact.VeryBearish, 12),
		new NewsEvent("Northville Dev CEO indicted for bribery and corruption", NewsImpact.VeryBearish, 11),
		new NewsEvent("NVD caught using substandard materials, all projects halted", NewsImpact.VeryBearish, 11),
		new NewsEvent("Northville Dev defaults on $40M construction loan", NewsImpact.VeryBearish, 12),
		new NewsEvent("Major Northville Dev fraud uncovered, SEC investigation launched", NewsImpact.VeryBearish, 12)
	};

	private static readonly NewsEvent[] PPR_News = new NewsEvent[26]
	{
		new NewsEvent("Paper Trail Financial lands exclusive crypto exchange license", NewsImpact.VeryBullish, 10),
		new NewsEvent("Paper Trail acquires rival lending firm in surprise $20M deal", NewsImpact.VeryBullish, 12),
		new NewsEvent("PPR launches offshore banking service, deposits flood in", NewsImpact.VeryBullish, 8),
		new NewsEvent("Paper Trail Financial approved as official payment processor", NewsImpact.VeryBullish, 10),
		new NewsEvent("Paper Trail reports 200% growth in loan originations", NewsImpact.Bullish),
		new NewsEvent("PPR expands to 3 new cities, client base doubles", NewsImpact.Bullish),
		new NewsEvent("Paper Trail's new mobile app hits #1 in finance category", NewsImpact.Bullish, 5),
		new NewsEvent("Analyst says PPR is 'the next fintech disruptor'", NewsImpact.Bullish, 5),
		new NewsEvent("Paper Trail secures line of credit from major bank", NewsImpact.Bullish),
		new NewsEvent("PPR profit margins soar as overhead costs shrink", NewsImpact.Bullish, 4),
		new NewsEvent("Paper Trail hires ex-Goldman exec as new CFO", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PPR passes 10,000 active accounts milestone", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Paper Trail receives positive fintech industry review", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("PPR introduces fee-free transfers for premium clients", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Paper Trail's loan default rate ticks up slightly", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("PPR faces minor regulatory compliance issue", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Paper Trail loses small business lending contract", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Paper Trail Financial hit with predatory lending allegations", NewsImpact.Bearish, 8),
		new NewsEvent("PPR client data breach exposes 5,000 accounts", NewsImpact.Bearish, 8),
		new NewsEvent("Paper Trail's biggest client pulls all accounts", NewsImpact.Bearish),
		new NewsEvent("State regulator fines Paper Trail $500K for violations", NewsImpact.Bearish),
		new NewsEvent("PPR quarterly losses mount as bad debts pile up", NewsImpact.Bearish, 8),
		new NewsEvent("BREAKING: Paper Trail Financial CEO arrested for wire fraud", NewsImpact.VeryBearish, 11),
		new NewsEvent("FBI raids Paper Trail offices, money laundering suspected", NewsImpact.VeryBearish, 12),
		new NewsEvent("Paper Trail Financial's banking license revoked", NewsImpact.VeryBearish, 11),
		new NewsEvent("Ponzi scheme allegations surface against Paper Trail", NewsImpact.VeryBearish, 12)
	};

	private static readonly NewsEvent[] SWP_News = new NewsEvent[26]
	{
		new NewsEvent("Sweatpants Supply signs massive Walmart distribution deal", NewsImpact.VeryBullish, 10),
		new NewsEvent("SWP goes viral on TikTok, orders surge 500%", NewsImpact.VeryBullish, 8),
		new NewsEvent("Sweatpants Supply wins government uniform contract for $15M", NewsImpact.VeryBullish, 12),
		new NewsEvent("Celebrity spotted in SWP gear, stock goes parabolic", NewsImpact.VeryBullish, 8),
		new NewsEvent("Sweatpants Supply opens 20 new retail kiosks in malls", NewsImpact.Bullish),
		new NewsEvent("SWP quarterly revenue doubles on streetwear trend", NewsImpact.Bullish),
		new NewsEvent("Sweatpants Supply launches premium athleisure line", NewsImpact.Bullish, 5),
		new NewsEvent("SWP online store traffic up 150% month over month", NewsImpact.Bullish, 5),
		new NewsEvent("Sweatpants Supply featured in Hypebeast as 'brand to watch'", NewsImpact.Bullish, 4),
		new NewsEvent("SWP expands warehouse capacity to meet demand surge", NewsImpact.Bullish),
		new NewsEvent("Sweatpants Supply adds new color line, pre-orders strong", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SWP hires social media influencer as brand ambassador", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Sweatpants Supply opens first international store", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SWP customer satisfaction ratings hit all-time high", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("Sweatpants Supply faces shipping delays from supplier", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SWP return rate increases after sizing complaints", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Sweatpants Supply's new line gets lukewarm reviews", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Sweatpants Supply caught using sweatshop labor overseas", NewsImpact.Bearish, 8),
		new NewsEvent("SWP fabric quality issues lead to mass product recall", NewsImpact.Bearish, 8),
		new NewsEvent("Major retailer drops Sweatpants Supply from shelves", NewsImpact.Bearish),
		new NewsEvent("SWP loses trademark lawsuit, forced to rebrand products", NewsImpact.Bearish, 8),
		new NewsEvent("Sweatpants Supply warehouse fire destroys $1M inventory", NewsImpact.Bearish),
		new NewsEvent("BREAKING: Sweatpants Supply busted for smuggling in shipments", NewsImpact.VeryBearish, 11),
		new NewsEvent("SWP founder arrested for tax fraud, assets frozen", NewsImpact.VeryBearish, 12),
		new NewsEvent("Sweatpants Supply files for bankruptcy as debts mount", NewsImpact.VeryBearish, 12),
		new NewsEvent("Health scare: SWP products contain toxic dye chemicals", NewsImpact.VeryBearish, 12)
	};

	private static readonly NewsEvent[] DLV_News = new NewsEvent[26]
	{
		new NewsEvent("DeliVape wins FDA approval for new nicotine-free product line", NewsImpact.VeryBullish, 12),
		new NewsEvent("DLV acquires top competitor, becomes market leader", NewsImpact.VeryBullish, 14),
		new NewsEvent("DeliVape lands exclusive airport retail deal worth $25M", NewsImpact.VeryBullish, 10),
		new NewsEvent("DeliVape's new CBD line sells out in every state", NewsImpact.VeryBullish, 8),
		new NewsEvent("DeliVape Industries opens 50th franchise location", NewsImpact.Bullish),
		new NewsEvent("DLV quarterly sales up 45% on new product launches", NewsImpact.Bullish),
		new NewsEvent("DeliVape's subscription box service gains 25K subscribers", NewsImpact.Bullish, 5),
		new NewsEvent("Analyst upgrades DLV: 'Dominant player in growing market'", NewsImpact.Bullish, 5),
		new NewsEvent("DeliVape partners with convenience store chain for distribution", NewsImpact.Bullish),
		new NewsEvent("DLV wins 'Best Vape Brand' at industry awards", NewsImpact.Bullish, 4),
		new NewsEvent("DeliVape launches loyalty program with early success", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DLV opens sleek new flagship store downtown", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DeliVape introduces eco-friendly packaging line", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("DLV hires experienced retail exec as COO", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DeliVape faces minor FDA labeling compliance issue", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("DLV same-store sales growth slows to single digits", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DeliVape loses one franchise location due to lease dispute", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DeliVape products banned in 3 states after health concerns", NewsImpact.Bearish, 10),
		new NewsEvent("DLV faces $3M lawsuit from customers over product safety", NewsImpact.Bearish, 8),
		new NewsEvent("DeliVape caught selling to minors, multiple stores fined", NewsImpact.Bearish, 8),
		new NewsEvent("New vaping regulations threaten DLV's core business model", NewsImpact.Bearish, 8),
		new NewsEvent("DeliVape franchise owners revolt over high royalty fees", NewsImpact.Bearish),
		new NewsEvent("BREAKING: DeliVape products linked to lung disease outbreak", NewsImpact.VeryBearish, 12),
		new NewsEvent("FDA issues emergency ban on DeliVape's top-selling product", NewsImpact.VeryBearish, 11),
		new NewsEvent("DeliVape CEO indicted for knowingly selling unsafe products", NewsImpact.VeryBearish, 11),
		new NewsEvent("Class action lawsuit: 10,000 DLV customers seek damages", NewsImpact.VeryBearish, 12)
	};

	private static readonly NewsEvent[] CRB_News = new NewsEvent[26]
	{
		new NewsEvent("Caribana Cruises launches ultra-luxury yacht service for billionaires", NewsImpact.VeryBullish, 10),
		new NewsEvent("CRB signs deal to build 3 new mega-ships worth $500M", NewsImpact.VeryBullish, 14),
		new NewsEvent("Caribana Cruises acquires private island for exclusive resort", NewsImpact.VeryBullish, 12),
		new NewsEvent("Caribana breaks booking records, every cruise sold out for 2 years", NewsImpact.VeryBullish, 10),
		new NewsEvent("Caribana Cruises reports 30% revenue growth, best quarter ever", NewsImpact.Bullish, 8),
		new NewsEvent("CRB's new Caribbean route generates record ticket sales", NewsImpact.Bullish),
		new NewsEvent("Caribana wins 'Best Cruise Line' award for 3rd year running", NewsImpact.Bullish, 5),
		new NewsEvent("CRB partners with luxury hotel chain for port experiences", NewsImpact.Bullish),
		new NewsEvent("Caribana's new all-inclusive package drives 40% more bookings", NewsImpact.Bullish),
		new NewsEvent("Analyst: CRB is 'the premium play in travel sector'", NewsImpact.Bullish, 5),
		new NewsEvent("Caribana Cruises expands fleet with new mid-size vessel", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CRB loyalty program reaches 500K members", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Caribana adds 5 new exotic port destinations", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("CRB onboard spending per guest increases 12%", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("Caribana Cruises faces rising fuel costs this quarter", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("CRB reports minor mechanical issues delay one voyage", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Caribana's budget cruise line underperforms expectations", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Caribana cruise ship runs aground, passengers evacuated", NewsImpact.Bearish, 8),
		new NewsEvent("CRB hit with $10M fine for environmental violations at sea", NewsImpact.Bearish, 8),
		new NewsEvent("Norovirus outbreak on Caribana flagship sickens 200 guests", NewsImpact.Bearish, 8),
		new NewsEvent("Caribana forced to cancel entire summer season due to repairs", NewsImpact.Bearish, 10),
		new NewsEvent("CRB loses major corporate event contract to competitor", NewsImpact.Bearish),
		new NewsEvent("BREAKING: Caribana cruise ship sinks, rescue operation underway", NewsImpact.VeryBearish, 12),
		new NewsEvent("Caribana CEO arrested for dumping toxic waste in ocean", NewsImpact.VeryBearish, 11),
		new NewsEvent("CRB faces $100M lawsuit after onboard accident kills passenger", NewsImpact.VeryBearish, 12),
		new NewsEvent("Caribana's entire fleet grounded by coast guard safety concerns", NewsImpact.VeryBearish, 11)
	};

	private static readonly NewsEvent[] PHX_News = new NewsEvent[26]
	{
		new NewsEvent("Phoenix Defense wins $500M Pentagon weapons contract", NewsImpact.VeryBullish, 14),
		new NewsEvent("PHX breakthrough: new missile defense system passes all tests", NewsImpact.VeryBullish, 12),
		new NewsEvent("Phoenix Defense merges with aerospace giant in $1B deal", NewsImpact.VeryBullish, 16),
		new NewsEvent("Government doubles Phoenix Defense budget allocation", NewsImpact.VeryBullish, 10),
		new NewsEvent("Phoenix Defense secures NATO supply agreement", NewsImpact.Bullish, 8),
		new NewsEvent("PHX quarterly earnings crush estimates by 25%", NewsImpact.Bullish),
		new NewsEvent("Phoenix Defense unveils next-gen surveillance drone", NewsImpact.Bullish),
		new NewsEvent("PHX wins cybersecurity contract with Department of Homeland Security", NewsImpact.Bullish, 8),
		new NewsEvent("Analyst: PHX is 'the safest defense play on the market'", NewsImpact.Bullish, 5),
		new NewsEvent("Phoenix Defense exports surge as allies increase spending", NewsImpact.Bullish),
		new NewsEvent("Phoenix Defense hires retired general as strategic advisor", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PHX receives security clearance upgrade for classified projects", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Phoenix Defense opens new R&D facility", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PHX wins small municipal security monitoring contract", NewsImpact.SlightlyBullish, 2),
		new NewsEvent("Phoenix Defense faces minor delay on prototype delivery", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("PHX loses bid on mid-tier government security contract", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Phoenix Defense's quarterly costs rise on R&D spending", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Phoenix Defense weapon system fails critical field test", NewsImpact.Bearish, 8),
		new NewsEvent("PHX loses major defense contract to competitor", NewsImpact.Bearish, 10),
		new NewsEvent("Pentagon audit finds cost overruns on Phoenix project", NewsImpact.Bearish, 8),
		new NewsEvent("Phoenix Defense faces congressional investigation over billing", NewsImpact.Bearish, 8),
		new NewsEvent("PHX prototype malfunction injures test crew", NewsImpact.Bearish),
		new NewsEvent("BREAKING: Phoenix Defense caught selling tech to hostile nations", NewsImpact.VeryBearish, 12),
		new NewsEvent("PHX classified data breach exposes national security secrets", NewsImpact.VeryBearish, 12),
		new NewsEvent("Phoenix Defense CEO arrested for espionage charges", NewsImpact.VeryBearish, 12),
		new NewsEvent("Government cancels all Phoenix Defense contracts pending review", NewsImpact.VeryBearish, 11)
	};

	private static readonly NewsEvent[] MarketWideNews = new NewsEvent[12]
	{
		new NewsEvent("Federal Reserve cuts interest rates, markets rally", NewsImpact.Bullish, 8),
		new NewsEvent("Government stimulus package boosts investor confidence", NewsImpact.Bullish, 8),
		new NewsEvent("Record employment numbers signal strong economy", NewsImpact.Bullish),
		new NewsEvent("Trade deal signed, tariffs reduced across the board", NewsImpact.Bullish, 8),
		new NewsEvent("Consumer spending surges to 10-year high", NewsImpact.Bullish),
		new NewsEvent("Tax reform passes, corporate rates slashed", NewsImpact.VeryBullish, 10),
		new NewsEvent("Federal Reserve raises rates, market sell-off begins", NewsImpact.Bearish, 8),
		new NewsEvent("Inflation hits 8%, purchasing power declining", NewsImpact.Bearish),
		new NewsEvent("Recession fears grow as GDP contracts for 2nd quarter", NewsImpact.VeryBearish, 12),
		new NewsEvent("Major bank failure sends shockwaves through markets", NewsImpact.VeryBearish, 10),
		new NewsEvent("Government shutdown looms, markets tumble", NewsImpact.Bearish),
		new NewsEvent("Global supply chain crisis worsens, costs skyrocket", NewsImpact.Bearish, 8)
	};


	// === EXPANSION STOCK NEWS (Sector-Based Stocks) ===

	private static readonly NewsEvent[] APEX_News = new NewsEvent[]
	{
		new NewsEvent("Apex Games' new title sells 10M copies in launch week", NewsImpact.VeryBullish, 12),
		new NewsEvent("APEX acquires top indie studio in $500M deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("Apex Games reports record quarterly revenue, up 45%", NewsImpact.Bullish, 8),
		new NewsEvent("APEX announces exclusive publishing deal with hit developer", NewsImpact.Bullish, 7),
		new NewsEvent("Apex Games' latest title wins Game of the Year award", NewsImpact.Bullish, 9),
		new NewsEvent("APEX expands into mobile gaming with promising launch", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Apex Games hires veteran studio head from competitor", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("APEX pre-orders for upcoming title exceed expectations", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Apex Games announces esports league partnership", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("APEX DLC expansion receives strong player reviews", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Apex Games delays highly anticipated sequel by 6 months", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("APEX loses exclusive licensing deal with major franchise", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Apex Games' new title receives mixed critical reviews", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("APEX faces minor microtransaction controversy online", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Apex Games' player count declines 10% quarter over quarter", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("APEX flagship game suffers critical server outage for days", NewsImpact.Bearish, 8),
		new NewsEvent("Apex Games faces $50M lawsuit over stolen game assets", NewsImpact.Bearish, 9),
		new NewsEvent("APEX revenue drops 25% as multiple titles underperform", NewsImpact.Bearish, 7),
		new NewsEvent("Apex Games CEO arrested for embezzling company funds", NewsImpact.VeryBearish, 13),
		new NewsEvent("APEX studio closure announced after massive financial fraud", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] SYNC_News = new NewsEvent[]
	{
		new NewsEvent("SyncShield wins $800M federal cybersecurity contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("SYNC stops nation-state attack, lands massive new deals", NewsImpact.VeryBullish, 12),
		new NewsEvent("SyncShield revenue up 50% as breaches drive demand", NewsImpact.Bullish, 8),
		new NewsEvent("SYNC launches zero-trust platform, enterprise adoption soars", NewsImpact.Bullish, 9),
		new NewsEvent("SyncShield signs 30 new Fortune 500 clients this quarter", NewsImpact.Bullish, 7),
		new NewsEvent("SYNC receives top rating from Gartner security report", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SyncShield hires former CIA cybersecurity director", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SYNC threat detection accuracy hits 99.7% in testing", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("SyncShield opens new security operations center", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SYNC achieves FedRAMP High authorization milestone", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SyncShield faces talent war as engineers get poached", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SYNC product update causes false positive alert surge", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("SyncShield loses mid-market client to cheaper rival", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SYNC sales cycle lengthening as budgets tighten", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes SyncShield growth rate decelerating", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SYNC client suffers breach despite SyncShield protection", NewsImpact.Bearish, 9),
		new NewsEvent("SyncShield itself gets hacked, internal data leaked", NewsImpact.Bearish, 8),
		new NewsEvent("SYNC revenue misses estimates, full-year guidance lowered", NewsImpact.Bearish, 7),
		new NewsEvent("SyncShield caught selling client data to third parties", NewsImpact.VeryBearish, 14),
		new NewsEvent("SYNC executive arrested for corporate espionage", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] DATA_News = new NewsEvent[]
	{
		new NewsEvent("DataVault signs $600M enterprise analytics mega-deal", NewsImpact.VeryBullish, 13),
		new NewsEvent("DATA platform adopted as standard by Fortune 100 firms", NewsImpact.VeryBullish, 12),
		new NewsEvent("DataVault Cloud revenue surges 55% year over year", NewsImpact.Bullish, 8),
		new NewsEvent("DATA launches real-time AI analytics to rave reviews", NewsImpact.Bullish, 9),
		new NewsEvent("DataVault named leader in Gartner Magic Quadrant", NewsImpact.Bullish, 7),
		new NewsEvent("DATA customer retention rate hits 97% this quarter", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DataVault hires top data scientist from Google", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DATA expands cloud infrastructure to 3 new regions", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("DataVault launches free tier, drives rapid adoption", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DATA partners with major consulting firm for rollouts", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DataVault faces cloud infrastructure cost pressure", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("DATA product outage impacts clients for 4 hours", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("DataVault loses key enterprise client to Snowflake", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DATA cash burn rate concerns some analysts", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("DataVault hiring freeze announced amid cost review", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DATA suffers major data breach, client trust shaken", NewsImpact.Bearish, 9),
		new NewsEvent("DataVault revenue misses estimates by wide margin", NewsImpact.Bearish, 8),
		new NewsEvent("DATA sued for mishandling client data in EU courts", NewsImpact.Bearish, 7),
		new NewsEvent("DataVault caught mining client data for resale", NewsImpact.VeryBearish, 14),
		new NewsEvent("DATA CFO arrested for inflating revenue figures", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] CHIP_News = new NewsEvent[]
	{
		new NewsEvent("ChipForge lands $2B contract for next-gen AI chips", NewsImpact.VeryBullish, 14),
		new NewsEvent("CHIP achieves 2nm process breakthrough ahead of rivals", NewsImpact.VeryBullish, 13),
		new NewsEvent("ChipForge revenue up 40% on surging AI chip demand", NewsImpact.Bullish, 8),
		new NewsEvent("CHIP secures exclusive deal with major tech company", NewsImpact.Bullish, 9),
		new NewsEvent("ChipForge expands fab capacity with $5B new facility", NewsImpact.Bullish, 7),
		new NewsEvent("CHIP yield rates improve to industry-leading 95%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("ChipForge hires top process engineer from TSMC", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("CHIP wins government subsidy for domestic production", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("ChipForge files patent for advanced packaging tech", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CHIP signs supply agreement with automotive OEM", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("ChipForge faces rising silicon wafer costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("CHIP new process node delayed by 3 months", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("ChipForge loses automotive chip order to competitor", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("CHIP fab utilization rate dips below 80%", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns CHIP inventory buildup accelerating", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("ChipForge fab contamination halts production for weeks", NewsImpact.Bearish, 9),
		new NewsEvent("CHIP loses major client as they develop in-house chips", NewsImpact.Bearish, 8),
		new NewsEvent("ChipForge revenue drops 20% in industry downcycle", NewsImpact.Bearish, 7),
		new NewsEvent("CHIP caught selling restricted tech to sanctioned nations", NewsImpact.VeryBearish, 14),
		new NewsEvent("ChipForge fab explosion destroys $1B in equipment", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] NEON_News = new NewsEvent[]
	{
		new NewsEvent("NeonFeed hits 500M monthly active users milestone", NewsImpact.VeryBullish, 12),
		new NewsEvent("NEON acquires rival platform in $3B deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("NeonFeed ad revenue surges 70% year over year", NewsImpact.Bullish, 8),
		new NewsEvent("NEON launches shopping feature, brands flock to platform", NewsImpact.Bullish, 9),
		new NewsEvent("NeonFeed named most downloaded app of the year", NewsImpact.Bullish, 7),
		new NewsEvent("NEON user engagement time up 25% after algorithm update", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("NeonFeed partners with major music label for content", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("NEON opens creator monetization program to rave reviews", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("NeonFeed expands to 10 new international markets", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("NEON featured in tech press as breakout app of the year", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("NeonFeed faces Congressional hearing on teen safety", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("NEON loses younger users to new competitor app", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("NeonFeed ad load increase draws user complaints", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("NEON content moderation failures generate bad press", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("NeonFeed growth rate slowing in key demographics", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("NEON suffers massive data breach exposing user data", NewsImpact.Bearish, 9),
		new NewsEvent("NeonFeed banned in 3 countries over privacy violations", NewsImpact.Bearish, 8),
		new NewsEvent("NEON loses major advertisers over content controversy", NewsImpact.Bearish, 7),
		new NewsEvent("NeonFeed caught secretly recording users, FTC sues", NewsImpact.VeryBearish, 14),
		new NewsEvent("NEON platform linked to teen harm, massive lawsuit filed", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] BYTE_News = new NewsEvent[]
	{
		new NewsEvent("ByteStorm AI model outperforms competitors in benchmarks", NewsImpact.VeryBullish, 12),
		new NewsEvent("BYTE closes $1B funding round at $10B valuation", NewsImpact.VeryBullish, 14),
		new NewsEvent("ByteStorm signs enterprise AI deal with Fortune 50 firm", NewsImpact.Bullish, 8),
		new NewsEvent("BYTE AI platform gains 200K paid subscribers", NewsImpact.Bullish, 9),
		new NewsEvent("ByteStorm named top AI company by MIT Technology Review", NewsImpact.Bullish, 7),
		new NewsEvent("BYTE hires top researcher from leading AI lab", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("ByteStorm launches developer API to strong adoption", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BYTE files key patent for novel training approach", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("ByteStorm demo impresses audience at AI conference", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BYTE partners with cloud provider for GPU access", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("ByteStorm burns $30M monthly with no clear profit path", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BYTE AI model shows bias issues in audit report", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("ByteStorm product launch delayed by engineering issues", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BYTE loses key engineer to well-funded competitor", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst questions ByteStorm path to profitability", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BYTE accused of training AI on copyrighted material", NewsImpact.Bearish, 8),
		new NewsEvent("ByteStorm AI generates harmful content, PR crisis erupts", NewsImpact.Bearish, 9),
		new NewsEvent("BYTE misses revenue projections by significant margin", NewsImpact.Bearish, 7),
		new NewsEvent("ByteStorm caught fabricating AI benchmark results", NewsImpact.VeryBearish, 14),
		new NewsEvent("BYTE co-founder sued for stealing IP from former employer", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] COAL_News = new NewsEvent[]
	{
		new NewsEvent("BlackRock Mining lands $400M utility coal supply contract", NewsImpact.VeryBullish, 12),
		new NewsEvent("COAL exports surge as energy crisis drives global demand", NewsImpact.VeryBullish, 13),
		new NewsEvent("BlackRock Mining reports record profit on high coal prices", NewsImpact.Bullish, 8),
		new NewsEvent("COAL opens new high-yield mine in West Virginia", NewsImpact.Bullish, 7),
		new NewsEvent("BlackRock Mining acquires rival for strategic reserves", NewsImpact.Bullish, 9),
		new NewsEvent("COAL production efficiency up 15% with new equipment", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BlackRock Mining secures favorable transport contract", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("COAL dividend increased for third consecutive quarter", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("BlackRock Mining passes environmental compliance review", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("COAL wins small industrial heating contract", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BlackRock Mining faces tighter emission regulations", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("COAL prices soften as natural gas becomes cheaper", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("BlackRock Mining hit with minor EPA compliance fine", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("COAL demand dips as utility shifts toward renewables", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("ESG funds divest from BlackRock Mining positions", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("COAL mine collapse traps workers, operations halted", NewsImpact.Bearish, 9),
		new NewsEvent("BlackRock Mining faces $100M environmental cleanup order", NewsImpact.Bearish, 8),
		new NewsEvent("COAL revenue drops 30% as coal demand plummets", NewsImpact.Bearish, 7),
		new NewsEvent("BlackRock Mining CEO arrested for safety violations", NewsImpact.VeryBearish, 14),
		new NewsEvent("COAL mine disaster kills workers, criminal charges filed", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] WIND_News = new NewsEvent[]
	{
		new NewsEvent("GreenWind wins $1.2B offshore wind mega-project contract", NewsImpact.VeryBullish, 14),
		new NewsEvent("WIND secures massive government renewable energy subsidy", NewsImpact.VeryBullish, 13),
		new NewsEvent("GreenWind Renewables revenue up 45% on capacity expansion", NewsImpact.Bullish, 8),
		new NewsEvent("WIND completes 500MW wind farm ahead of schedule", NewsImpact.Bullish, 7),
		new NewsEvent("GreenWind signs 20-year power purchase agreement", NewsImpact.Bullish, 9),
		new NewsEvent("WIND turbine efficiency hits new record in field tests", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("GreenWind hires veteran energy executive as COO", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("WIND secures favorable grid interconnection deal", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("GreenWind breaks ground on new onshore wind farm", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("WIND receives community approval for expansion project", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GreenWind faces turbine supply chain delays", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("WIND subsidy renewal uncertain in upcoming budget", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("GreenWind output below expectations due to low wind", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("WIND construction costs rise on steel price increase", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst downgrades WIND citing subsidy dependence", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("GreenWind turbine collapse damages neighboring property", NewsImpact.Bearish, 8),
		new NewsEvent("WIND loses major power contract to solar competitor", NewsImpact.Bearish, 9),
		new NewsEvent("GreenWind revenue drops as government cuts subsidies", NewsImpact.Bearish, 7),
		new NewsEvent("WIND caught falsifying energy output data to investors", NewsImpact.VeryBearish, 14),
		new NewsEvent("GreenWind turbine kills endangered birds, project halted", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] FUEL_News = new NewsEvent[]
	{
		new NewsEvent("PetroPeak profits surge as crude oil hits $120/barrel", NewsImpact.VeryBullish, 13),
		new NewsEvent("FUEL acquires competitor refinery, doubles capacity", NewsImpact.VeryBullish, 14),
		new NewsEvent("PetroPeak Refining reports record quarterly margins", NewsImpact.Bullish, 8),
		new NewsEvent("FUEL secures long-term crude supply at favorable rates", NewsImpact.Bullish, 7),
		new NewsEvent("PetroPeak expands into jet fuel segment with new contract", NewsImpact.Bullish, 9),
		new NewsEvent("FUEL refinery upgrade improves output by 20%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("PetroPeak raises dividend amid strong cash flow", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FUEL signs fuel supply deal with regional airline", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("PetroPeak passes environmental inspection cleanly", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FUEL adds biofuel blending capability to plant", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PetroPeak faces rising crude oil input costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("FUEL refinery maintenance shutdown cuts quarterly output", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("PetroPeak hit with minor environmental compliance issue", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FUEL margins compress as gasoline demand softens", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns FUEL vulnerable to EV adoption trend", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("PetroPeak refinery explosion forces emergency shutdown", NewsImpact.Bearish, 9),
		new NewsEvent("FUEL faces $80M EPA fine for emissions violations", NewsImpact.Bearish, 8),
		new NewsEvent("PetroPeak revenue crashes as oil prices collapse", NewsImpact.Bearish, 7),
		new NewsEvent("FUEL refinery fire kills workers, criminal probe launched", NewsImpact.VeryBearish, 14),
		new NewsEvent("PetroPeak caught dumping toxic waste, CEO indicted", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] NUKE_News = new NewsEvent[]
	{
		new NewsEvent("AtomCore wins approval for revolutionary small modular reactor", NewsImpact.VeryBullish, 14),
		new NewsEvent("NUKE secures $2B government nuclear energy contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("AtomCore Energy completes first reactor on time and budget", NewsImpact.Bullish, 8),
		new NewsEvent("NUKE signs power purchase deal with major utility", NewsImpact.Bullish, 9),
		new NewsEvent("AtomCore receives fast-track NRC licensing approval", NewsImpact.Bullish, 7),
		new NewsEvent("NUKE hires former DOE nuclear chief as advisor", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("AtomCore passes all safety stress tests with flying colors", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("NUKE fuel recycling technology shows promising results", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("AtomCore breaks ground on second reactor facility", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("NUKE wins small industrial heat supply contract", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("AtomCore faces NRC review delays on reactor design", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("NUKE construction costs escalate beyond initial estimates", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("AtomCore faces local opposition to proposed plant site", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("NUKE fuel supply costs increase due to uranium prices", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes NUKE timeline to revenue keeps slipping", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("AtomCore reactor fails safety inspection, shutdown ordered", NewsImpact.Bearish, 9),
		new NewsEvent("NUKE faces $200M cost overrun on reactor construction", NewsImpact.Bearish, 8),
		new NewsEvent("AtomCore loses utility contract to cheaper wind power", NewsImpact.Bearish, 7),
		new NewsEvent("NUKE radiation leak at test facility, evacuation ordered", NewsImpact.VeryBearish, 14),
		new NewsEvent("AtomCore CEO arrested for falsifying safety reports", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] VOLT_News = new NewsEvent[]
	{
		new NewsEvent("VoltDrive achieves solid-state battery breakthrough", NewsImpact.VeryBullish, 14),
		new NewsEvent("VOLT signs $3B supply deal with major automaker", NewsImpact.VeryBullish, 13),
		new NewsEvent("VoltDrive Batteries revenue doubles on EV boom", NewsImpact.Bullish, 8),
		new NewsEvent("VOLT opens new gigafactory ahead of schedule", NewsImpact.Bullish, 7),
		new NewsEvent("VoltDrive battery range exceeds 600 miles in testing", NewsImpact.Bullish, 9),
		new NewsEvent("VOLT receives government subsidy for domestic production", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("VoltDrive hires top battery scientist from competitor", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("VOLT recycling program reduces material costs 15%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("VoltDrive files patent for fast-charging technology", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("VOLT wins small fleet electrification contract", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("VoltDrive faces lithium supply constraints", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("VOLT production yield issues delay customer deliveries", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("VoltDrive loses bid for government fleet contract", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("VOLT battery costs rise on raw material price spike", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes VOLT margins under pressure from competition", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("VoltDrive battery fire in customer vehicle triggers recall", NewsImpact.Bearish, 9),
		new NewsEvent("VOLT loses major automaker contract to Asian rival", NewsImpact.Bearish, 8),
		new NewsEvent("VoltDrive revenue misses as EV demand slows", NewsImpact.Bearish, 7),
		new NewsEvent("VOLT battery defect linked to vehicle fires, mass recall", NewsImpact.VeryBearish, 14),
		new NewsEvent("VoltDrive caught using child-mined cobalt, scandal erupts", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] CURE_News = new NewsEvent[]
	{
		new NewsEvent("CureTech vaccine passes Phase III with 96% efficacy", NewsImpact.VeryBullish, 14),
		new NewsEvent("CURE receives FDA fast-track approval for cancer therapy", NewsImpact.VeryBullish, 13),
		new NewsEvent("CureTech Biomedical revenue triples on vaccine sales", NewsImpact.Bullish, 8),
		new NewsEvent("CURE signs $500M government vaccine stockpile contract", NewsImpact.Bullish, 9),
		new NewsEvent("CureTech pipeline shows promise in multiple indications", NewsImpact.Bullish, 7),
		new NewsEvent("CURE begins Phase II trial for promising new drug", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CureTech hires renowned immunologist as research VP", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("CURE receives orphan drug designation from FDA", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("CureTech partners with university for research program", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CURE publishes encouraging preclinical data", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("CureTech faces FDA delay on supplemental application", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("CURE clinical trial enrollment slower than expected", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("CureTech R&D costs surge with no near-term revenue", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("CURE faces patent challenge from generic manufacturer", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst cuts CURE price target on pipeline concerns", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("CureTech vaccine shows serious side effects in trial", NewsImpact.Bearish, 9),
		new NewsEvent("CURE Phase III trial fails to meet primary endpoint", NewsImpact.Bearish, 8),
		new NewsEvent("CureTech faces FDA warning letter over manufacturing", NewsImpact.Bearish, 7),
		new NewsEvent("CURE vaccine recalled after adverse reactions reported", NewsImpact.VeryBearish, 14),
		new NewsEvent("CureTech caught falsifying clinical trial data", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] PILL_News = new NewsEvent[]
	{
		new NewsEvent("PharmaCore blockbuster drug approved, $5B revenue potential", NewsImpact.VeryBullish, 14),
		new NewsEvent("PILL acquires biotech rival in $8B mega-merger", NewsImpact.VeryBullish, 13),
		new NewsEvent("PharmaCore Industries reports 35% revenue growth", NewsImpact.Bullish, 8),
		new NewsEvent("PILL wins exclusive distribution rights for top-selling drug", NewsImpact.Bullish, 9),
		new NewsEvent("PharmaCore pipeline yields three promising late-stage drugs", NewsImpact.Bullish, 7),
		new NewsEvent("PILL raises dividend for 12th consecutive year", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("PharmaCore earns FDA breakthrough therapy designation", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PILL expands manufacturing to meet growing demand", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("PharmaCore launches patient assistance program", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("PILL files patent extension for key revenue drug", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PharmaCore faces generic competition on aging patents", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("PILL pricing under scrutiny from Senate committee", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("PharmaCore loses small patent case to generic maker", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("PILL manufacturing costs rise on supply chain issues", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes PharmaCore pipeline thinner than peers", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("PharmaCore drug recalled after fatal side effects emerge", NewsImpact.Bearish, 9),
		new NewsEvent("PILL faces $2B lawsuit over opioid marketing practices", NewsImpact.Bearish, 8),
		new NewsEvent("PharmaCore revenue drops as blockbuster goes generic", NewsImpact.Bearish, 7),
		new NewsEvent("PILL executives indicted for price-fixing conspiracy", NewsImpact.VeryBearish, 14),
		new NewsEvent("PharmaCore caught hiding negative trial data from FDA", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] ROBO_News = new NewsEvent[]
	{
		new NewsEvent("MediBot Surgical system achieves 99.8% success rate", NewsImpact.VeryBullish, 14),
		new NewsEvent("ROBO signs $1B deal to equip 200 hospitals globally", NewsImpact.VeryBullish, 13),
		new NewsEvent("MediBot revenue up 60% as hospitals adopt robotic surgery", NewsImpact.Bullish, 8),
		new NewsEvent("ROBO receives FDA clearance for new orthopedic system", NewsImpact.Bullish, 9),
		new NewsEvent("MediBot Surgical expands into European and Asian markets", NewsImpact.Bullish, 7),
		new NewsEvent("ROBO installs 50th surgical system this quarter", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MediBot hires top surgeon as clinical advisory director", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("ROBO launches next-gen precision instrument set", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("MediBot wins innovation award at medical tech expo", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("ROBO training program graduates 500 surgeons", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MediBot faces supply chain delays on key components", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("ROBO competition intensifies from Asian manufacturers", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("MediBot installation backlog grows to 6 months", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("ROBO faces rising component costs from chip shortage", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns ROBO valuation stretched versus peers", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MediBot surgical error injures patient, lawsuit filed", NewsImpact.Bearish, 9),
		new NewsEvent("ROBO faces FDA recall on faulty calibration component", NewsImpact.Bearish, 8),
		new NewsEvent("MediBot revenue misses as hospital budgets tighten", NewsImpact.Bearish, 7),
		new NewsEvent("ROBO system malfunction during surgery causes death", NewsImpact.VeryBearish, 14),
		new NewsEvent("MediBot caught concealing device failure reports from FDA", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] GENE_News = new NewsEvent[]
	{
		new NewsEvent("GeneKey breakthrough enables early cancer detection", NewsImpact.VeryBullish, 13),
		new NewsEvent("GENE signs $400M insurance coverage deal for all members", NewsImpact.VeryBullish, 12),
		new NewsEvent("GeneKey Diagnostics revenue up 55% on test demand", NewsImpact.Bullish, 8),
		new NewsEvent("GENE launches at-home genetic testing kit, orders surge", NewsImpact.Bullish, 9),
		new NewsEvent("GeneKey earns Medicare reimbursement approval", NewsImpact.Bullish, 7),
		new NewsEvent("GENE adds pharmacogenomics testing to its platform", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("GeneKey partners with major hospital network", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GENE test accuracy validated in peer-reviewed study", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("GeneKey hires renowned geneticist as chief scientist", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("GENE expands testing panel to cover 500 conditions", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GeneKey faces competition from cheaper testing kits", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("GENE reimbursement rates cut by insurance provider", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("GeneKey test turnaround times lengthen to 3 weeks", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("GENE faces privacy concerns over genetic data storage", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes GeneKey margins declining quarter over quarter", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("GeneKey test produces false positive cancer results", NewsImpact.Bearish, 9),
		new NewsEvent("GENE faces class-action over genetic data misuse", NewsImpact.Bearish, 8),
		new NewsEvent("GeneKey revenue drops as at-home test fad cools", NewsImpact.Bearish, 7),
		new NewsEvent("GENE caught selling genetic data to pharma without consent", NewsImpact.VeryBearish, 14),
		new NewsEvent("GeneKey lab contamination produces thousands of wrong results", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] VAXX_News = new NewsEvent[]
	{
		new NewsEvent("PandemicShield wins $2B government pandemic stockpile deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("VAXX vaccine platform proves effective against novel pathogen", NewsImpact.VeryBullish, 13),
		new NewsEvent("PandemicShield revenue surges on disease outbreak fears", NewsImpact.Bullish, 8),
		new NewsEvent("VAXX rapid test kit deployed globally in WHO partnership", NewsImpact.Bullish, 9),
		new NewsEvent("PandemicShield signs contracts with 30 national governments", NewsImpact.Bullish, 7),
		new NewsEvent("VAXX begins Phase I trial for universal flu vaccine", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("PandemicShield receives emergency use authorization", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("VAXX pandemic simulation software adopted by CDC", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("PandemicShield opens new vaccine production facility", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("VAXX hires former WHO director as strategic advisor", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("PandemicShield faces scrutiny over vaccine pricing", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("VAXX revenue dips as pandemic fears recede", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("PandemicShield stockpile contract renewal delayed", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("VAXX faces competition from established vaccine makers", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst questions VAXX valuation in non-pandemic period", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("PandemicShield vaccine shows reduced efficacy in studies", NewsImpact.Bearish, 9),
		new NewsEvent("VAXX faces $500M lawsuit over vaccine side effects", NewsImpact.Bearish, 8),
		new NewsEvent("PandemicShield loses government contract to competitor", NewsImpact.Bearish, 7),
		new NewsEvent("VAXX vaccine causes severe reactions, emergency recall", NewsImpact.VeryBearish, 14),
		new NewsEvent("PandemicShield caught cutting corners on safety testing", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] MALL_News = new NewsEvent[]
	{
		new NewsEvent("MegaMall acquires premium retail portfolio for $800M", NewsImpact.VeryBullish, 13),
		new NewsEvent("MALL signs anchor deals with 5 major retail brands", NewsImpact.VeryBullish, 12),
		new NewsEvent("MegaMall Holdings reports 98% occupancy rate, record high", NewsImpact.Bullish, 8),
		new NewsEvent("MALL foot traffic surges 30% on holiday shopping season", NewsImpact.Bullish, 7),
		new NewsEvent("MegaMall raises dividend for 8th consecutive quarter", NewsImpact.Bullish, 9),
		new NewsEvent("MALL completes renovation of 3 flagship properties", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MegaMall adds entertainment venues to boost traffic", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MALL secures favorable refinancing on $200M debt", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("MegaMall tenant satisfaction survey shows improvement", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MALL wins zoning approval for mixed-use expansion", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MegaMall faces rising property tax assessments", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MALL loses mid-tier tenant to e-commerce shift", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("MegaMall food court renovation over budget", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MALL occupancy slips slightly in suburban locations", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns MALL vulnerable to retail downturn", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MegaMall anchor tenant files bankruptcy, vacates space", NewsImpact.Bearish, 9),
		new NewsEvent("MALL property values drop 15% in real estate correction", NewsImpact.Bearish, 8),
		new NewsEvent("MegaMall forced to cut dividend amid declining revenue", NewsImpact.Bearish, 7),
		new NewsEvent("MALL defaults on $300M mortgage, foreclosure looms", NewsImpact.VeryBearish, 14),
		new NewsEvent("MegaMall CEO indicted for investor fraud scheme", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] FOOD_News = new NewsEvent[]
	{
		new NewsEvent("FastFeast signs 500-store international expansion deal", NewsImpact.VeryBullish, 13),
		new NewsEvent("FOOD acquired by restaurant conglomerate for premium", NewsImpact.VeryBullish, 14),
		new NewsEvent("FastFeast Restaurants reports same-store sales up 25%", NewsImpact.Bullish, 8),
		new NewsEvent("FOOD viral menu item drives record quarterly revenue", NewsImpact.Bullish, 7),
		new NewsEvent("FastFeast named #1 fast-food chain by consumer survey", NewsImpact.Bullish, 9),
		new NewsEvent("FOOD opens 30 new franchise locations this quarter", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FastFeast launches delivery partnership with major app", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FOOD loyalty program surpasses 2M active members", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("FastFeast introduces value menu, traffic increases", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FOOD wins Best Franchise Opportunity award", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FastFeast faces rising food ingredient costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("FOOD minimum wage increase squeezes profit margins", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("FastFeast closes 10 underperforming locations", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FOOD faces customer complaints over shrinking portions", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("FastFeast franchisee lawsuit over fee structure", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FOOD hit with E. coli outbreak at multiple locations", NewsImpact.Bearish, 9),
		new NewsEvent("FastFeast faces $30M class-action over labor practices", NewsImpact.Bearish, 8),
		new NewsEvent("FOOD revenue drops as consumers cut dining spending", NewsImpact.Bearish, 7),
		new NewsEvent("FastFeast CEO arrested for tax evasion and fraud", NewsImpact.VeryBearish, 14),
		new NewsEvent("FOOD mass food poisoning hospitalizes hundreds", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] SHOP_News = new NewsEvent[]
	{
		new NewsEvent("QuickCart Commerce hits 100M active users milestone", NewsImpact.VeryBullish, 12),
		new NewsEvent("SHOP acquires logistics startup, creates delivery empire", NewsImpact.VeryBullish, 14),
		new NewsEvent("QuickCart revenue surges 65% on e-commerce boom", NewsImpact.Bullish, 8),
		new NewsEvent("SHOP launches same-day delivery in 50 metro areas", NewsImpact.Bullish, 9),
		new NewsEvent("QuickCart named fastest growing e-commerce platform", NewsImpact.Bullish, 7),
		new NewsEvent("SHOP seller count passes 500K active merchants", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("QuickCart launches B2B wholesale marketplace", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SHOP mobile app redesign drives conversion up 20%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("QuickCart partners with major payment processor", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SHOP international expansion enters 5 new countries", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("QuickCart faces rising customer acquisition costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SHOP delivery times increase as logistics strain", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("QuickCart loses market share to Amazon in key category", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SHOP return rate increases, cutting into margins", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes QuickCart cash burn rate accelerating", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("QuickCart platform suffers major outage during peak sales", NewsImpact.Bearish, 9),
		new NewsEvent("SHOP faces FTC probe over counterfeit goods on platform", NewsImpact.Bearish, 8),
		new NewsEvent("QuickCart revenue misses as e-commerce growth cools", NewsImpact.Bearish, 7),
		new NewsEvent("SHOP caught inflating GMV numbers, SEC investigates", NewsImpact.VeryBearish, 14),
		new NewsEvent("QuickCart data breach exposes 20M customer payment records", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] BREW_News = new NewsEvent[]
	{
		new NewsEvent("HopHead Breweries signs $200M national distribution deal", NewsImpact.VeryBullish, 12),
		new NewsEvent("BREW acquired by major beverage conglomerate", NewsImpact.VeryBullish, 14),
		new NewsEvent("HopHead reports 40% revenue growth on craft beer boom", NewsImpact.Bullish, 8),
		new NewsEvent("BREW wins Gold Medal at Great American Beer Festival", NewsImpact.Bullish, 7),
		new NewsEvent("HopHead opens 10 new taproom locations nationwide", NewsImpact.Bullish, 9),
		new NewsEvent("BREW launches seltzer line to strong early demand", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HopHead featured on popular craft beer TV show", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BREW canning line upgrade increases production 30%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("HopHead signs shelf space deal with grocery chain", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BREW hires award-winning brewmaster from Europe", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HopHead faces rising hop and grain ingredient costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BREW same-store sales flatten as competition grows", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("HopHead loses tap handles at key restaurant chain", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BREW packaging redesign receives mixed consumer response", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Craft beer market saturation concerns weigh on BREW", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("HopHead beer recalled over contamination concerns", NewsImpact.Bearish, 9),
		new NewsEvent("BREW faces $10M lawsuit from former distribution partner", NewsImpact.Bearish, 8),
		new NewsEvent("HopHead revenue drops as craft beer trend fades", NewsImpact.Bearish, 7),
		new NewsEvent("BREW founder arrested for DUI, faces public backlash", NewsImpact.VeryBearish, 13),
		new NewsEvent("HopHead caught watering down flagship products", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] DRIP_News = new NewsEvent[]
	{
		new NewsEvent("DripDrop collab with Kanye sells out in 30 seconds", NewsImpact.VeryBullish, 12),
		new NewsEvent("DRIP signs global licensing deal worth $150M", NewsImpact.VeryBullish, 14),
		new NewsEvent("DripDrop Streetwear revenue triples on viral hype", NewsImpact.Bullish, 8),
		new NewsEvent("DRIP featured in Vogue as brand of the year", NewsImpact.Bullish, 7),
		new NewsEvent("DripDrop opens flagship stores in NYC and Tokyo", NewsImpact.Bullish, 9),
		new NewsEvent("DRIP new drop sells out online in under 2 minutes", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DripDrop signs social media influencer mega-deal", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DRIP Instagram following hits 5M milestone", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("DripDrop launches accessories line to early success", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DRIP resale prices climbing on secondary market", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DripDrop faces backlash over high retail prices", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("DRIP latest drop receives mixed streetwear reviews", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("DripDrop shipping delays frustrate loyal customers", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DRIP faces copyright dispute with smaller designer", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Streetwear trend shifting away from DripDrop aesthetic", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DripDrop caught using sweatshop labor, boycott begins", NewsImpact.Bearish, 9),
		new NewsEvent("DRIP revenue drops 30% as hype cycle fades", NewsImpact.Bearish, 8),
		new NewsEvent("DripDrop hit with trademark lawsuit from luxury brand", NewsImpact.Bearish, 7),
		new NewsEvent("DRIP founder exposed in counterfeit materials scandal", NewsImpact.VeryBearish, 14),
		new NewsEvent("DripDrop products cause skin reactions, mass recall", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] FILM_News = new NewsEvent[]
	{
		new NewsEvent("DreamFrame film earns $1.5B worldwide box office", NewsImpact.VeryBullish, 14),
		new NewsEvent("FILM acquires streaming rights deal worth $2B", NewsImpact.VeryBullish, 13),
		new NewsEvent("DreamFrame Studios wins 5 Academy Awards", NewsImpact.Bullish, 8),
		new NewsEvent("FILM franchise sequel breaks opening weekend records", NewsImpact.Bullish, 9),
		new NewsEvent("DreamFrame signs exclusive deal with top director", NewsImpact.Bullish, 7),
		new NewsEvent("FILM trailer breaks YouTube view record for studio", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DreamFrame secures rights to best-selling book series", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FILM theme park attraction deal signed", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("DreamFrame hires acclaimed showrunner for TV division", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FILM merchandising revenue exceeds projections", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DreamFrame summer blockbuster underperforms opening", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("FILM production costs escalate on flagship project", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("DreamFrame loses bidding war for popular IP rights", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FILM faces talent dispute, key actor exits franchise", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Box office trends softening for DreamFrame genre", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DreamFrame film bombs, $200M write-down expected", NewsImpact.Bearish, 9),
		new NewsEvent("FILM faces $100M lawsuit from former partner studio", NewsImpact.Bearish, 8),
		new NewsEvent("DreamFrame revenue drops as theatrical market shrinks", NewsImpact.Bearish, 7),
		new NewsEvent("FILM studio head fired amid harassment allegations", NewsImpact.VeryBearish, 14),
		new NewsEvent("DreamFrame accounting fraud exposed, SEC investigates", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] MEME_News = new NewsEvent[]
	{
		new NewsEvent("ViralVentures influencer campaign generates $500M in sales", NewsImpact.VeryBullish, 12),
		new NewsEvent("MEME acquires major talent agency in surprise deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("ViralVentures Media revenue surges 80% on ad deals", NewsImpact.Bullish, 8),
		new NewsEvent("MEME top influencer hits 100M followers across platforms", NewsImpact.Bullish, 7),
		new NewsEvent("ViralVentures signs exclusive deal with Fortune 500 brand", NewsImpact.Bullish, 9),
		new NewsEvent("MEME launches new creator management platform", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("ViralVentures signs 20 rising content creators", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MEME brand deal pipeline hits record levels", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("ViralVentures podcast network downloads surge", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MEME featured in Forbes media power list", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("ViralVentures top influencer involved in controversy", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MEME faces brand safety concerns from advertisers", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("ViralVentures loses key creator to rival agency", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MEME ad rates decline as market becomes saturated", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Platform algorithm change hurts MEME creator reach", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("ViralVentures influencer scam exposed, brands flee", NewsImpact.Bearish, 9),
		new NewsEvent("MEME revenue drops as influencer marketing bubble pops", NewsImpact.Bearish, 8),
		new NewsEvent("ViralVentures faces FTC probe over undisclosed sponsorships", NewsImpact.Bearish, 7),
		new NewsEvent("MEME top creator arrested, company stock tanks", NewsImpact.VeryBearish, 14),
		new NewsEvent("ViralVentures caught running bot farms to inflate metrics", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] STRM_News = new NewsEvent[]
	{
		new NewsEvent("StreamKing hits 200M subscribers globally", NewsImpact.VeryBullish, 13),
		new NewsEvent("STRM signs exclusive deal for world's biggest sports league", NewsImpact.VeryBullish, 14),
		new NewsEvent("StreamKing revenue up 50% on subscriber growth surge", NewsImpact.Bullish, 8),
		new NewsEvent("STRM original series breaks all-time viewership records", NewsImpact.Bullish, 9),
		new NewsEvent("StreamKing achieves first profitable quarter", NewsImpact.Bullish, 7),
		new NewsEvent("STRM launches ad-supported tier with strong uptake", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("StreamKing wins 3 Emmy Awards for original content", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("STRM expands to 15 new international markets", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("StreamKing secures rights to popular anime catalog", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("STRM user engagement time up 20% after UI redesign", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("StreamKing loses exclusive rights to rival platform", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("STRM subscriber growth slowing in mature markets", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("StreamKing content spend exceeds guidance by 15%", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("STRM faces password sharing crackdown backlash", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst downgrades STRM on content cost concerns", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("StreamKing loses 5M subscribers after price hike", NewsImpact.Bearish, 9),
		new NewsEvent("STRM original film bombs, $100M production write-off", NewsImpact.Bearish, 8),
		new NewsEvent("StreamKing faces $200M lawsuit from content creators", NewsImpact.Bearish, 7),
		new NewsEvent("STRM suffers week-long outage, subscribers flee", NewsImpact.VeryBearish, 14),
		new NewsEvent("StreamKing caught inflating subscriber numbers", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] BUZZ_News = new NewsEvent[]
	{
		new NewsEvent("BuzzFeed Digital hits 500M monthly page views", NewsImpact.VeryBullish, 11),
		new NewsEvent("BUZZ acquires major news outlet in surprise deal", NewsImpact.VeryBullish, 13),
		new NewsEvent("BuzzFeed ad revenue surges 60% on programmatic growth", NewsImpact.Bullish, 8),
		new NewsEvent("BUZZ viral content drives record engagement quarter", NewsImpact.Bullish, 7),
		new NewsEvent("BuzzFeed Digital named top digital publisher by AdAge", NewsImpact.Bullish, 9),
		new NewsEvent("BUZZ launches premium subscription tier", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BuzzFeed hires award-winning investigative journalist", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BUZZ newsletter subscribers surpass 5M", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("BuzzFeed podcast network ad revenue growing steadily", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BUZZ expands video content team for social platforms", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BuzzFeed faces declining ad rates in competitive market", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BUZZ traffic dips 10% as social algorithms change", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("BuzzFeed lays off 5% of editorial staff", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BUZZ faces credibility questions over clickbait content", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Digital ad market softness impacts BUZZ revenue", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BuzzFeed faces defamation lawsuit over false reporting", NewsImpact.Bearish, 8),
		new NewsEvent("BUZZ revenue drops 25% as advertisers pull spending", NewsImpact.Bearish, 9),
		new NewsEvent("BuzzFeed loses major advertising partnership", NewsImpact.Bearish, 7),
		new NewsEvent("BUZZ caught publishing fabricated stories, mass firings", NewsImpact.VeryBearish, 14),
		new NewsEvent("BuzzFeed Digital files for bankruptcy protection", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] BANK_News = new NewsEvent[]
	{
		new NewsEvent("FirstNational acquires two regional banks, doubles assets", NewsImpact.VeryBullish, 13),
		new NewsEvent("BANK profits surge as interest rate environment favors lending", NewsImpact.VeryBullish, 12),
		new NewsEvent("FirstNational Bancorp reports record net interest income", NewsImpact.Bullish, 8),
		new NewsEvent("BANK deposits grow 25% as customers flee troubled rivals", NewsImpact.Bullish, 9),
		new NewsEvent("FirstNational wins Best Regional Bank award for 2nd year", NewsImpact.Bullish, 7),
		new NewsEvent("BANK opens 10 new branches in underserved communities", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FirstNational mortgage originations up 15% this quarter", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BANK digital banking app reaches 1M active users", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("FirstNational raises dividend by 5%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BANK passes all regulatory stress tests comfortably", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FirstNational faces rising loan delinquency rates", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BANK net interest margin compressed by rate environment", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("FirstNational loses key commercial banking client", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BANK compliance costs rise on new regulations", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes FirstNational loan growth slowing", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FirstNational faces bank run fears after social media panic", NewsImpact.Bearish, 9),
		new NewsEvent("BANK forced to take large loan loss provision", NewsImpact.Bearish, 8),
		new NewsEvent("FirstNational loses $200M on commercial real estate loans", NewsImpact.Bearish, 7),
		new NewsEvent("BANK placed under FDIC watch amid liquidity concerns", NewsImpact.VeryBearish, 14),
		new NewsEvent("FirstNational executives charged with hiding bad loans", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] COIN_News = new NewsEvent[]
	{
		new NewsEvent("CoinVault Exchange volume hits $5B in single day", NewsImpact.VeryBullish, 12),
		new NewsEvent("COIN secures full regulatory approval in 50 states", NewsImpact.VeryBullish, 13),
		new NewsEvent("CoinVault revenue doubles as crypto market rallies", NewsImpact.Bullish, 8),
		new NewsEvent("COIN launches institutional trading desk, big money flows in", NewsImpact.Bullish, 9),
		new NewsEvent("CoinVault user base surpasses 5M active traders", NewsImpact.Bullish, 7),
		new NewsEvent("COIN adds 25 new trading pairs including trending tokens", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CoinVault launches staking rewards program", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("COIN mobile app reaches #1 in finance category", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("CoinVault reduces trading fees to attract market share", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("COIN partners with payment processor for fiat on-ramp", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("CoinVault faces slow withdrawal complaints from users", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("COIN trading volume drops 30% in crypto bear market", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("CoinVault API outage disrupts trading during rally", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("COIN competitor launches with lower fees and bonuses", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("CoinVault delists several tokens amid low liquidity", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("COIN exchange hacked, $50M in user funds stolen", NewsImpact.Bearish, 9),
		new NewsEvent("SEC subpoenas CoinVault over unregistered securities", NewsImpact.Bearish, 8),
		new NewsEvent("CoinVault freezes all withdrawals citing liquidity crisis", NewsImpact.Bearish, 7),
		new NewsEvent("COIN caught operating as unregistered broker-dealer", NewsImpact.VeryBearish, 14),
		new NewsEvent("CoinVault insolvent, customer funds missing from reserves", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] SAFE_News = new NewsEvent[]
	{
		new NewsEvent("SafeHaven acquires rival insurer in $5B mega-merger", NewsImpact.VeryBullish, 14),
		new NewsEvent("SAFE profits surge as claims hit multi-year lows", NewsImpact.VeryBullish, 13),
		new NewsEvent("SafeHaven Insurance reports record underwriting profit", NewsImpact.Bullish, 8),
		new NewsEvent("SAFE expands into health insurance market with strong launch", NewsImpact.Bullish, 9),
		new NewsEvent("SafeHaven raises dividend for 15th consecutive year", NewsImpact.Bullish, 7),
		new NewsEvent("SAFE premium rates increased 8% on policy renewals", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SafeHaven launches digital claims processing platform", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SAFE investment portfolio returns exceed benchmarks", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("SafeHaven customer retention rate hits 94%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SAFE wins regional Best Insurance Provider award", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SafeHaven faces rising reinsurance costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SAFE claims spike after regional weather events", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("SafeHaven loses large commercial client to competitor", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SAFE investment portfolio takes hit on market volatility", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes SafeHaven combined ratio deteriorating", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SafeHaven faces $500M in hurricane damage claims", NewsImpact.Bearish, 9),
		new NewsEvent("SAFE hit with class-action over denied claims practices", NewsImpact.Bearish, 8),
		new NewsEvent("SafeHaven forced to boost reserves by $300M", NewsImpact.Bearish, 7),
		new NewsEvent("SAFE executives charged with systematic claims denial fraud", NewsImpact.VeryBearish, 14),
		new NewsEvent("SafeHaven insolvent after catastrophic event losses", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] LEND_News = new NewsEvent[]
	{
		new NewsEvent("QuickLend reaches $5B in total loans originated", NewsImpact.VeryBullish, 12),
		new NewsEvent("LEND secures major bank partnership for credit facility", NewsImpact.VeryBullish, 13),
		new NewsEvent("QuickLend Fintech revenue up 55% on lending volume", NewsImpact.Bullish, 8),
		new NewsEvent("LEND default rates hit record lows, profitability soars", NewsImpact.Bullish, 9),
		new NewsEvent("QuickLend launches small business lending product", NewsImpact.Bullish, 7),
		new NewsEvent("LEND app downloads surge after marketing campaign", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("QuickLend hires seasoned banking exec as CEO", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("LEND approval times cut to under 5 minutes", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("QuickLend borrower satisfaction score hits 4.6 stars", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("LEND expands to personal loan market segment", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("QuickLend faces rising default rates on subprime loans", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("LEND growth slows as lending competition intensifies", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("QuickLend compliance costs rise on new regulations", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("LEND faces scrutiny over high interest rate practices", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst questions QuickLend credit quality of loan book", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("QuickLend suffers wave of loan defaults, provisions surge", NewsImpact.Bearish, 9),
		new NewsEvent("LEND faces state AG investigation over predatory lending", NewsImpact.Bearish, 8),
		new NewsEvent("QuickLend revenue drops as credit markets tighten", NewsImpact.Bearish, 7),
		new NewsEvent("LEND caught approving fraudulent loan applications", NewsImpact.VeryBearish, 14),
		new NewsEvent("QuickLend Ponzi scheme allegations, assets frozen", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] BOLT_News = new NewsEvent[]
	{
		new NewsEvent("BoltAero wins $1.5B jet engine components contract", NewsImpact.VeryBullish, 14),
		new NewsEvent("BOLT selected as sole supplier for next-gen fighter program", NewsImpact.VeryBullish, 13),
		new NewsEvent("BoltAero Components revenue up 35% on aerospace demand", NewsImpact.Bullish, 8),
		new NewsEvent("BOLT secures multi-year deal with major airline manufacturer", NewsImpact.Bullish, 9),
		new NewsEvent("BoltAero opens advanced manufacturing facility", NewsImpact.Bullish, 7),
		new NewsEvent("BOLT receives AS9100 quality certification upgrade", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BoltAero hires former Boeing supply chain director", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BOLT signs deal to supply parts for space program", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("BoltAero precision manufacturing yield rate improves", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BOLT wins small defense subcontract for avionics parts", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BoltAero faces titanium supply chain constraints", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BOLT delivery delays impact customer satisfaction", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("BoltAero loses small commercial aviation contract", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BOLT manufacturing costs rise on raw material prices", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes BoltAero backlog growth decelerating", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BoltAero component failure implicated in aircraft incident", NewsImpact.Bearish, 9),
		new NewsEvent("BOLT faces $100M recall on defective engine components", NewsImpact.Bearish, 8),
		new NewsEvent("BoltAero revenue drops as airline orders slow", NewsImpact.Bearish, 7),
		new NewsEvent("BOLT parts found to have falsified inspection records", NewsImpact.VeryBearish, 14),
		new NewsEvent("BoltAero component linked to fatal crash, grounding order", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] HAUL_News = new NewsEvent[]
	{
		new NewsEvent("HaulMaster wins $600M Amazon freight logistics contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("HAUL acquires rival fleet, becomes top-3 US carrier", NewsImpact.VeryBullish, 14),
		new NewsEvent("HaulMaster Logistics revenue up 40% on shipping boom", NewsImpact.Bullish, 8),
		new NewsEvent("HAUL adds 800 new trucks to long-haul fleet", NewsImpact.Bullish, 7),
		new NewsEvent("HaulMaster signs exclusive deal with major retailer", NewsImpact.Bullish, 9),
		new NewsEvent("HAUL fuel efficiency program saves $5M annually", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HaulMaster driver retention rate improves to 88%", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HAUL opens new distribution hub in central US", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("HaulMaster wins Carrier of the Year award", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HAUL launches EV truck pilot program for short haul", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HaulMaster faces rising diesel fuel cost pressures", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("HAUL driver shortage forces some route cancellations", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("HaulMaster loses regional contract to cheaper carrier", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("HAUL fleet maintenance costs rise 12% this quarter", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("New trucking regulation increases HAUL compliance costs", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("HaulMaster truck involved in fatal highway accident", NewsImpact.Bearish, 9),
		new NewsEvent("HAUL fined by DOT for safety violations on fleet", NewsImpact.Bearish, 8),
		new NewsEvent("HaulMaster freight rates collapse amid shipping glut", NewsImpact.Bearish, 7),
		new NewsEvent("HAUL drivers strike shuts down entire fleet", NewsImpact.VeryBearish, 14),
		new NewsEvent("HaulMaster CEO arrested for falsifying safety records", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] WELD_News = new NewsEvent[]
	{
		new NewsEvent("SteelForge lands $500M infrastructure supply contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("WELD profits surge as construction boom drives demand", NewsImpact.VeryBullish, 12),
		new NewsEvent("SteelForge Materials revenue up 30% on steel prices", NewsImpact.Bullish, 8),
		new NewsEvent("WELD secures exclusive supply deal with major builder", NewsImpact.Bullish, 9),
		new NewsEvent("SteelForge opens new production mill with added capacity", NewsImpact.Bullish, 7),
		new NewsEvent("WELD production costs decline on energy savings", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SteelForge wins sustainability award for green steel", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("WELD raises dividend on strong cash flow", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("SteelForge signs supply contract with government", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("WELD inventory well-positioned for building season", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SteelForge faces rising iron ore input costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("WELD demand softens as housing starts decline", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("SteelForge loses contract bid to overseas supplier", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("WELD tariff uncertainty clouds forward guidance", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns WELD margins under cyclical pressure", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SteelForge plant accident injures workers, shutdown ordered", NewsImpact.Bearish, 9),
		new NewsEvent("WELD revenue drops 20% as construction activity slows", NewsImpact.Bearish, 8),
		new NewsEvent("SteelForge faces $50M fine for environmental violations", NewsImpact.Bearish, 7),
		new NewsEvent("WELD steel found structurally deficient, buildings at risk", NewsImpact.VeryBearish, 14),
		new NewsEvent("SteelForge executives charged with price-fixing scheme", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] GEAR_News = new NewsEvent[]
	{
		new NewsEvent("AutoGear wins $800M factory automation mega-contract", NewsImpact.VeryBullish, 14),
		new NewsEvent("GEAR breakthrough robot cuts manufacturing costs 50%", NewsImpact.VeryBullish, 13),
		new NewsEvent("AutoGear Robotics revenue up 45% on automation demand", NewsImpact.Bullish, 8),
		new NewsEvent("GEAR signs multi-year deal with top automaker", NewsImpact.Bullish, 9),
		new NewsEvent("AutoGear named leader in industrial robotics by analysts", NewsImpact.Bullish, 7),
		new NewsEvent("GEAR launches next-gen collaborative robot platform", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("AutoGear hires top robotics engineer from competitor", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GEAR installs 100th automation system this quarter", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("AutoGear files patent for AI-guided assembly system", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("GEAR wins small food processing automation contract", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("AutoGear faces supply chain delays on key sensors", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("GEAR customer order delays due to installation backlog", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("AutoGear loses bid to Japanese robotics competitor", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("GEAR rising component costs squeeze profit margins", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes AutoGear growth moderating from peaks", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("AutoGear robot malfunction causes factory floor injuries", NewsImpact.Bearish, 9),
		new NewsEvent("GEAR faces product recall on safety defect in robot arm", NewsImpact.Bearish, 8),
		new NewsEvent("AutoGear revenue misses as capex spending cools", NewsImpact.Bearish, 7),
		new NewsEvent("GEAR robot crushes worker, massive liability lawsuit", NewsImpact.VeryBearish, 14),
		new NewsEvent("AutoGear caught falsifying safety certifications", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] WING_News = new NewsEvent[]
	{
		new NewsEvent("SkyBudget Airlines doubles fleet with $2B aircraft order", NewsImpact.VeryBullish, 14),
		new NewsEvent("WING passenger numbers surge to 50M annual flyers", NewsImpact.VeryBullish, 13),
		new NewsEvent("SkyBudget reports record revenue on 95% load factor", NewsImpact.Bullish, 8),
		new NewsEvent("WING launches 30 new routes to popular destinations", NewsImpact.Bullish, 7),
		new NewsEvent("SkyBudget achieves lowest cost-per-seat-mile in industry", NewsImpact.Bullish, 9),
		new NewsEvent("WING adds ancillary revenue stream with loyalty program", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SkyBudget on-time performance hits 90% milestone", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("WING expands to 10 new airports this quarter", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("SkyBudget signs fuel hedging deal at favorable rates", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("WING app bookings surpass 60% of total sales", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SkyBudget faces rising jet fuel costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("WING flight cancellations increase due to weather", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("SkyBudget receives customer complaints over fees", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("WING loses gate slots at congested hub airport", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns SkyBudget profit margins razor thin", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SkyBudget plane makes emergency landing, safety concerns", NewsImpact.Bearish, 9),
		new NewsEvent("WING faces DOT fine for consumer protection violations", NewsImpact.Bearish, 8),
		new NewsEvent("SkyBudget revenue drops as travel demand weakens", NewsImpact.Bearish, 7),
		new NewsEvent("WING aircraft involved in runway incident, fleet grounded", NewsImpact.VeryBearish, 14),
		new NewsEvent("SkyBudget CEO arrested for defrauding investors", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] SHIP_News = new NewsEvent[]
	{
		new NewsEvent("DeepSea Shipping rates surge as global trade booms", NewsImpact.VeryBullish, 13),
		new NewsEvent("SHIP acquires competitor fleet, controls key trade routes", NewsImpact.VeryBullish, 14),
		new NewsEvent("DeepSea Shipping Co revenue up 50% on freight demand", NewsImpact.Bullish, 8),
		new NewsEvent("SHIP launches 5 new mega-container vessels", NewsImpact.Bullish, 7),
		new NewsEvent("DeepSea signs long-term contracts with major shippers", NewsImpact.Bullish, 9),
		new NewsEvent("SHIP fuel efficiency program cuts costs by 12%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DeepSea expands port partnerships in Asia", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SHIP container utilization rate hits 97%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("DeepSea raises dividend on strong cash generation", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SHIP wins contract for government cargo transport", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DeepSea faces rising bunker fuel costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SHIP port congestion delays impact delivery schedules", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("DeepSea loses shipping lane to competitor on pricing", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SHIP new vessel delivery delayed by shipyard backlog", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Freight rates softening in SHIP key trade routes", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DeepSea vessel runs aground, major cleanup costs expected", NewsImpact.Bearish, 9),
		new NewsEvent("SHIP hit with $50M fine for ocean pollution violations", NewsImpact.Bearish, 8),
		new NewsEvent("DeepSea revenue drops as global trade contracts", NewsImpact.Bearish, 7),
		new NewsEvent("SHIP cargo vessel sinks, environmental disaster declared", NewsImpact.VeryBearish, 14),
		new NewsEvent("DeepSea caught smuggling contraband in shipping containers", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] RIDE_News = new NewsEvent[]
	{
		new NewsEvent("ZipRide reaches 100M rides per month milestone", NewsImpact.VeryBullish, 12),
		new NewsEvent("RIDE achieves first profitable year, stock soars", NewsImpact.VeryBullish, 14),
		new NewsEvent("ZipRide Mobility revenue up 55% on ridership growth", NewsImpact.Bullish, 8),
		new NewsEvent("RIDE launches autonomous vehicle pilot in 3 cities", NewsImpact.Bullish, 9),
		new NewsEvent("ZipRide expands to 50 new international cities", NewsImpact.Bullish, 7),
		new NewsEvent("RIDE driver satisfaction improves after pay increase", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("ZipRide launches corporate accounts for businesses", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("RIDE app update cuts wait times by 30%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("ZipRide partners with transit agency for last-mile", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("RIDE loyalty program hits 5M active members", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("ZipRide faces driver protests over commission rates", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("RIDE cash burn remains high with no clear profit path", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("ZipRide loses market share in key metro to competitor", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("RIDE insurance costs rise amid accident claims surge", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Regulatory changes threaten RIDE gig worker model", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("ZipRide driver causes fatal accident, safety under fire", NewsImpact.Bearish, 9),
		new NewsEvent("RIDE faces class-action from drivers over classification", NewsImpact.Bearish, 8),
		new NewsEvent("ZipRide revenue drops as commuter patterns shift", NewsImpact.Bearish, 7),
		new NewsEvent("RIDE autonomous vehicle kills pedestrian, program halted", NewsImpact.VeryBearish, 14),
		new NewsEvent("ZipRide caught surge pricing during emergency, CEO resigns", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] FARM_News = new NewsEvent[]
	{
		new NewsEvent("HarvestKing acquires competitor in $1B agriculture deal", NewsImpact.VeryBullish, 14),
		new NewsEvent("FARM profits surge as crop prices hit decade highs", NewsImpact.VeryBullish, 13),
		new NewsEvent("HarvestKing Agri reports record harvest yield this season", NewsImpact.Bullish, 8),
		new NewsEvent("FARM exports surge on international food demand", NewsImpact.Bullish, 7),
		new NewsEvent("HarvestKing signs long-term supply deal with food giant", NewsImpact.Bullish, 9),
		new NewsEvent("FARM precision agriculture tech improves yields 18%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HarvestKing receives organic certification for new fields", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FARM raises dividend on strong agricultural season", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("HarvestKing opens grain storage facility in Midwest", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FARM automation reduces labor costs by 15%", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HarvestKing faces drought conditions in key growing region", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("FARM input costs rise on fertilizer price increases", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("HarvestKing loses export contract to South American rival", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FARM crop insurance claims rise after weather damage", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Commodity prices softening impacts FARM revenue outlook", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("HarvestKing entire crop contaminated by pesticide runoff", NewsImpact.Bearish, 9),
		new NewsEvent("FARM faces $80M EPA fine for water pollution", NewsImpact.Bearish, 8),
		new NewsEvent("HarvestKing revenue drops 25% on devastating drought", NewsImpact.Bearish, 7),
		new NewsEvent("FARM livestock disease outbreak forces mass culling", NewsImpact.VeryBearish, 14),
		new NewsEvent("HarvestKing caught selling contaminated produce, recalls", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] FERT_News = new NewsEvent[]
	{
		new NewsEvent("GrowMax signs $400M fertilizer supply mega-contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("FERT profits surge as global fertilizer shortage drives prices up", NewsImpact.VeryBullish, 14),
		new NewsEvent("GrowMax Fertilizers revenue up 45% on strong demand", NewsImpact.Bullish, 8),
		new NewsEvent("FERT launches innovative slow-release formula to rave reviews", NewsImpact.Bullish, 7),
		new NewsEvent("GrowMax opens new production plant, doubles capacity", NewsImpact.Bullish, 9),
		new NewsEvent("FERT signs supply deal with major agriculture cooperative", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("GrowMax receives environmental sustainability award", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FERT production efficiency up 20% with process upgrade", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("GrowMax launches organic fertilizer line", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FERT export orders increase from Asian markets", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GrowMax faces rising natural gas feedstock costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("FERT demand dips in off-season planting period", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("GrowMax loses contract bid to overseas manufacturer", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FERT faces new environmental regulations on runoff", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes FERT margins under pressure from imports", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("GrowMax fertilizer linked to groundwater contamination", NewsImpact.Bearish, 9),
		new NewsEvent("FERT faces $60M EPA fine for emissions violations", NewsImpact.Bearish, 8),
		new NewsEvent("GrowMax revenue drops as farmers cut fertilizer spending", NewsImpact.Bearish, 7),
		new NewsEvent("FERT plant explosion kills workers, production halted", NewsImpact.VeryBearish, 14),
		new NewsEvent("GrowMax caught selling banned chemical compounds", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] GRUB_News = new NewsEvent[]
	{
		new NewsEvent("FarmToFork signs $500M supply deal with major grocer", NewsImpact.VeryBullish, 13),
		new NewsEvent("GRUB acquired by food conglomerate at significant premium", NewsImpact.VeryBullish, 14),
		new NewsEvent("FarmToFork Processing revenue up 35% on food demand", NewsImpact.Bullish, 8),
		new NewsEvent("GRUB launches plant-based product line to strong sales", NewsImpact.Bullish, 7),
		new NewsEvent("FarmToFork opens automated processing facility", NewsImpact.Bullish, 9),
		new NewsEvent("GRUB secures shelf space with 3 national retailers", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("FarmToFork wins food safety excellence award", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("GRUB packaging innovation reduces costs by 10%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("FarmToFork expands frozen food line to new markets", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("GRUB signs co-packing deal for private label products", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("FarmToFork faces rising commodity input costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("GRUB product recall impacts one SKU, limited scope", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("FarmToFork loses private label contract to competitor", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("GRUB labor costs rise amid food worker wage increases", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns GRUB margins vulnerable to commodity swings", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("FarmToFork product causes illness, nationwide recall ordered", NewsImpact.Bearish, 9),
		new NewsEvent("GRUB fails USDA inspection at primary processing plant", NewsImpact.Bearish, 8),
		new NewsEvent("FarmToFork revenue drops as consumer spending tightens", NewsImpact.Bearish, 7),
		new NewsEvent("GRUB contaminated product hospitalizes hundreds", NewsImpact.VeryBearish, 14),
		new NewsEvent("FarmToFork executives charged with food safety cover-up", NewsImpact.VeryBearish, 13),
	};

	// === EXPANSION STOCK NEWS (Additional Stocks) ===

	private static readonly NewsEvent[] HAWK_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("HawkEye wins $2.4B Pentagon drone contract", NewsImpact.VeryBullish, 12),
		new NewsEvent("HAWK drones deployed in NATO joint operation", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("HawkEye reports record Q3 revenue, up 34%", NewsImpact.Bullish, 8),
		new NewsEvent("HAWK secures exclusive deal with allied nation", NewsImpact.Bullish, 7),
		new NewsEvent("HawkEye unveils next-gen stealth drone platform", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("HAWK receives analyst upgrade to Outperform", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HawkEye hires former Air Force general as COO", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HAWK drone passes latest FAA certification test", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("HawkEye opens new manufacturing plant in Texas", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HAWK awarded small border surveillance contract", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("HAWK drone delivery to client delayed by 3 months", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("HawkEye faces supply chain issues on key components", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Analyst downgrades HAWK to Hold on valuation", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("HawkEye loses bid for Coast Guard contract", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("HAWK pilot program sees minor software glitch", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("HAWK drone crashes during military demo exercise", NewsImpact.Bearish, 8),
		new NewsEvent("Congress threatens to cut HawkEye budget allocation", NewsImpact.Bearish, 7),
		new NewsEvent("HawkEye sued by rival over patent infringement", NewsImpact.Bearish, 9),
		// VeryBearish (2)
		new NewsEvent("HAWK classified drone tech leaked to foreign state", NewsImpact.VeryBearish, 13),
		new NewsEvent("HawkEye CEO arrested for defense contract fraud", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] SPYR_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("SpyderTech wins $1.8B homeland security contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("SPYR surveillance tech adopted by Five Eyes alliance", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("SpyderTech earnings crush estimates by 40%", NewsImpact.Bullish, 8),
		new NewsEvent("SPYR launches AI-powered facial recognition suite", NewsImpact.Bullish, 7),
		new NewsEvent("SpyderTech expands into European defense markets", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("SPYR secures small municipal surveillance deal", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SpyderTech partners with major telecom for 5G mesh", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SPYR receives favorable analyst coverage initiation", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("SpyderTech files patent for next-gen sensor array", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SPYR demo impresses attendees at DefCon expo", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Privacy group files complaint against SpyderTech", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SPYR product rollout pushed back to next quarter", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SpyderTech loses small airport security contract", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Analyst cuts SPYR price target by 8%", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SpyderTech faces minor data handling audit", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("SPYR surveillance system breached by hackers", NewsImpact.Bearish, 9),
		new NewsEvent("Senate committee investigates SpyderTech practices", NewsImpact.Bearish, 8),
		new NewsEvent("SpyderTech revenue drops 18% on contract delays", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("SPYR caught illegally surveilling US citizens", NewsImpact.VeryBearish, 14),
		new NewsEvent("SpyderTech exec indicted for bribery of officials", NewsImpact.VeryBearish, 12),
	};

	private static readonly NewsEvent[] TANK_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("IronClad lands $3.1B armored vehicle Army contract", NewsImpact.VeryBullish, 14),
		new NewsEvent("TANK selected as sole supplier for NATO fleet upgrade", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("IronClad posts best quarterly profit in company history", NewsImpact.Bullish, 8),
		new NewsEvent("TANK unveils revolutionary blast-resistant hull design", NewsImpact.Bullish, 9),
		new NewsEvent("IronClad signs multi-year deal with allied government", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("TANK receives analyst upgrade on strong order backlog", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("IronClad opens second production line in Michigan", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("TANK wins small police fleet armoring contract", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("IronClad hires top engineer from competitor firm", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("TANK vehicle passes extreme terrain certification", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("IronClad faces steel price increase pressures", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("TANK vehicle prototype fails cold weather testing", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("IronClad delivery schedule slips by 6 weeks", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Analyst notes TANK margins under pressure", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("IronClad loses Australian defense bid to rival", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("TANK armored vehicle recalled over safety defect", NewsImpact.Bearish, 9),
		new NewsEvent("IronClad revenue misses estimates by 15%", NewsImpact.Bearish, 7),
		new NewsEvent("Pentagon audit flags IronClad for cost overruns", NewsImpact.Bearish, 8),
		// VeryBearish (2)
		new NewsEvent("TANK vehicle explosion kills soldiers during drill", NewsImpact.VeryBearish, 13),
		new NewsEvent("IronClad CEO arrested for kickback scheme", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] DOGE_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("DogeHash discovers high-efficiency mining algorithm", NewsImpact.VeryBullish, 10),
		new NewsEvent("DOGE mining output triples as crypto market surges", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("DogeHash secures cheap hydroelectric power contract", NewsImpact.Bullish, 7),
		new NewsEvent("DOGE farm expansion adds 10,000 new mining rigs", NewsImpact.Bullish, 8),
		new NewsEvent("Celebrity influencer endorses DogeHash publicly", NewsImpact.Bullish, 6),
		// SlightlyBullish (5)
		new NewsEvent("DOGE mining profitability up 12% this month", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DogeHash featured in crypto magazine cover story", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DOGE opens new rig facility in cool-climate region", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("DogeHash community hits 500K followers on social", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DOGE adds support for three new altcoins", NewsImpact.SlightlyBullish, 4),
		// SlightlyBearish (5)
		new NewsEvent("DogeHash electricity costs rise 8% this quarter", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("DOGE mining difficulty increase cuts margins", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Crypto influencer dumps DOGE holdings live on stream", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("DogeHash rig shipment delayed from manufacturer", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("DOGE hash rate dips amid cooling system failures", NewsImpact.SlightlyBearish, 4),
		// Bearish (3)
		new NewsEvent("DogeHash facility raided for illegal power siphoning", NewsImpact.Bearish, 8),
		new NewsEvent("DOGE loses 40% of mining revenue in crypto crash", NewsImpact.Bearish, 9),
		new NewsEvent("SEC investigating DogeHash for misleading investors", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("DogeHash exposed as running fake mining operations", NewsImpact.VeryBearish, 12),
		new NewsEvent("DOGE founder flees country with investor funds", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] MOON_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("MoonYield DeFi TVL surges past $800M milestone", NewsImpact.VeryBullish, 10),
		new NewsEvent("MOON protocol gets institutional backing from hedge fund", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("MoonYield launches high-APY staking vault product", NewsImpact.Bullish, 7),
		new NewsEvent("MOON token listed on two major exchanges", NewsImpact.Bullish, 8),
		new NewsEvent("MoonYield passes third-party smart contract audit", NewsImpact.Bullish, 6),
		// SlightlyBullish (5)
		new NewsEvent("MOON daily active users up 20% week over week", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MoonYield partners with popular wallet provider", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MOON community governance proposal passes vote", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("MoonYield launches referral bonus program", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("Crypto analyst calls MOON undervalued gem", NewsImpact.SlightlyBullish, 4),
		// SlightlyBearish (5)
		new NewsEvent("MoonYield APY drops below advertised rates", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MOON token unlock floods market with new supply", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Competitor launches rival yield farm with better rates", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MoonYield delays planned chain migration", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Crypto blogger questions MOON tokenomics model", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("MoonYield smart contract exploit drains $12M", NewsImpact.Bearish, 9),
		new NewsEvent("MOON yield payouts suspended pending investigation", NewsImpact.Bearish, 8),
		new NewsEvent("Regulator warns MoonYield may be unregistered security", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("MoonYield exposed as elaborate Ponzi scheme", NewsImpact.VeryBearish, 14),
		new NewsEvent("MOON founders vanish as protocol collapses overnight", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] RUGP_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("RugPull NFT volume hits all-time high of $200M", NewsImpact.VeryBullish, 10),
		new NewsEvent("Major celebrity launches exclusive collection on RUGP", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("RugPull signs partnership with top gaming studio", NewsImpact.Bullish, 7),
		new NewsEvent("RUGP marketplace adds fiat on-ramp for new users", NewsImpact.Bullish, 6),
		new NewsEvent("RugPull monthly active traders double to 50K", NewsImpact.Bullish, 8),
		// SlightlyBullish (5)
		new NewsEvent("RUGP launches improved creator verification system", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("RugPull featured in mainstream tech publication", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("RUGP reduces platform fees to attract sellers", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("New blue-chip NFT project chooses RugPull platform", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("RugPull adds support for multi-chain NFTs", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Fake NFT collection found listed on RUGP platform", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("RugPull trading volume dips 15% month over month", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("RUGP faces user complaints about slow withdrawals", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Prominent artist pulls collection from RugPull", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("NFT market cools, RUGP floor prices slide", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("RugPull hit with class-action over stolen artwork", NewsImpact.Bearish, 8),
		new NewsEvent("RUGP platform suffers data breach, wallets exposed", NewsImpact.Bearish, 9),
		new NewsEvent("Major NFT project on RugPull turns out to be scam", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("FBI raids RugPull offices over money laundering", NewsImpact.VeryBearish, 13),
		new NewsEvent("RUGP insiders caught wash-trading to fake volume", NewsImpact.VeryBearish, 12),
	};

	private static readonly NewsEvent[] MDF_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("MudFlat wins Best American Whiskey at World Spirits", NewsImpact.VeryBullish, 12),
		new NewsEvent("MDF acquired by major spirits conglomerate for $400M", NewsImpact.VeryBullish, 14),
		// Bullish (3)
		new NewsEvent("MudFlat Distillery expands distribution to 30 states", NewsImpact.Bullish, 8),
		new NewsEvent("MDF moonshine brand goes viral on social media", NewsImpact.Bullish, 7),
		new NewsEvent("MudFlat reports 45% revenue growth year over year", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("MDF launches limited-edition aged bourbon line", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MudFlat opens tasting room and distillery tours", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MDF featured on popular food and drink TV show", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("MudFlat secures shelf space at major retail chain", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MDF hires award-winning master distiller", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("MudFlat faces barley shortage from poor harvest", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MDF moonshine recalled in one state over labeling", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Competitor undercuts MudFlat pricing in key market", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("MDF tasting room construction delayed by permits", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MudFlat loses regional bartender competition", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("ATF investigates MudFlat for licensing violations", NewsImpact.Bearish, 8),
		new NewsEvent("MDF product makes customers sick, batch recalled", NewsImpact.Bearish, 9),
		new NewsEvent("MudFlat revenue drops as craft spirits market cools", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("MudFlat distillery destroyed in fire, total loss", NewsImpact.VeryBearish, 13),
		new NewsEvent("MDF founder arrested for running illegal still ops", NewsImpact.VeryBearish, 12),
	};

	private static readonly NewsEvent[] TCH_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("TeraChem wins $1.2B government research contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("TCH discovers breakthrough compound with FDA fast-track", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("TeraChem Labs revenue up 28% on new client wins", NewsImpact.Bullish, 8),
		new NewsEvent("TCH lands exclusive pharma manufacturing partnership", NewsImpact.Bullish, 9),
		new NewsEvent("TeraChem opens state-of-the-art research facility", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("TCH receives patent approval for novel reagent", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("TeraChem hires renowned chemist as research lead", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("TCH signs supply deal with university research labs", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("TeraChem passes ISO 9001 quality recertification", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("TCH adds three new compounds to product catalog", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("TeraChem faces minor EPA compliance citation", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("TCH chemical shipment delayed by new regulations", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("TeraChem loses small contract to overseas lab", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("TCH R&D spending rises faster than revenue growth", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes TeraChem margins thinning slightly", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("TCH lab accident causes toxic chemical spill", NewsImpact.Bearish, 9),
		new NewsEvent("TeraChem loses government clearance for key project", NewsImpact.Bearish, 8),
		new NewsEvent("DEA investigates TeraChem over precursor chemicals", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("TeraChem caught supplying restricted substances", NewsImpact.VeryBearish, 14),
		new NewsEvent("TCH facility explosion injures dozens of workers", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] KLR_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Killer Kush secures nationwide distribution license", NewsImpact.VeryBullish, 12),
		new NewsEvent("KLR awarded exclusive state cultivation mega-contract", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("Killer Kush Gardens revenue doubles year over year", NewsImpact.Bullish, 8),
		new NewsEvent("KLR opens three new grow facilities across West Coast", NewsImpact.Bullish, 7),
		new NewsEvent("Killer Kush strain wins Cannabis Cup top prize", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("KLR introduces high-potency premium flower line", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Killer Kush partners with popular dispensary chain", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("KLR harvest yields up 15% with new growing tech", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Analyst upgrades KLR on strong sector momentum", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Killer Kush featured in industry trade publication", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("KLR faces oversupply pressure in saturated market", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Killer Kush wholesale prices drop 10% this quarter", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("KLR cultivation permit renewal delayed by county", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Competitor undercuts Killer Kush in key dispensaries", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("KLR crop yield slightly below projections this cycle", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("Killer Kush fails state pesticide testing on batch", NewsImpact.Bearish, 8),
		new NewsEvent("KLR sued by employees over working conditions", NewsImpact.Bearish, 7),
		new NewsEvent("Federal crackdown threatens Killer Kush operations", NewsImpact.Bearish, 9),
		// VeryBearish (2)
		new NewsEvent("DEA raids Killer Kush Gardens, seizes all inventory", NewsImpact.VeryBearish, 14),
		new NewsEvent("KLR executives indicted for interstate trafficking", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] VPR_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Vapor Kingdom lands $500M international export deal", NewsImpact.VeryBullish, 12),
		new NewsEvent("VPR dominates market with patented pod system launch", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("Vapor Kingdom sales surge 60% in latest quarter", NewsImpact.Bullish, 8),
		new NewsEvent("VPR expands into five new European markets", NewsImpact.Bullish, 9),
		new NewsEvent("Vapor Kingdom signs endorsement with major athlete", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("VPR launches new nicotine-free flavor line", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Vapor Kingdom opens flagship retail store in LA", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("VPR wins design award for latest device hardware", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Vapor Kingdom online sales up 18% month over month", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("VPR signs distribution deal with convenience chain", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("New state tax on vape products impacts VPR margins", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Vapor Kingdom faces shipping delays on components", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("VPR loses shelf space to cheaper competitor brand", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("FDA requests additional data on VPR flavored pods", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Vapor Kingdom customer reviews trending negative", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("FDA bans two popular Vapor Kingdom flavor products", NewsImpact.Bearish, 9),
		new NewsEvent("VPR faces class-action over misleading health claims", NewsImpact.Bearish, 8),
		new NewsEvent("Vapor Kingdom revenue drops 22% on regulation fears", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("Teen hospitalized from VPR device, massive lawsuit", NewsImpact.VeryBearish, 13),
		new NewsEvent("Vapor Kingdom caught marketing to minors, CEO ousted", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] BRK_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("BrickHouse wins $800M federal affordable housing grant", NewsImpact.VeryBullish, 13),
		new NewsEvent("BRK selected for massive urban renewal project", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("BrickHouse completes 2,000-unit housing development", NewsImpact.Bullish, 8),
		new NewsEvent("BRK reports record occupancy rates across portfolio", NewsImpact.Bullish, 7),
		new NewsEvent("BrickHouse expands into three new metro markets", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("BRK secures favorable construction financing terms", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BrickHouse wins local community development award", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BRK pre-sales strong for upcoming townhome project", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("BrickHouse hires experienced VP of construction", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BRK announces modest dividend increase for holders", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("BrickHouse project delayed by permit backlog", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BRK construction costs rise 6% on lumber prices", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("BrickHouse faces NIMBYism opposition on new site", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BRK occupancy dips slightly in suburban portfolio", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Interest rate hike raises BrickHouse borrowing costs", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("BRK housing units fail city building code inspection", NewsImpact.Bearish, 8),
		new NewsEvent("BrickHouse sued by tenants over mold and safety", NewsImpact.Bearish, 9),
		new NewsEvent("BRK loses key government housing contract to rival", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("BrickHouse building collapses, tenants evacuated", NewsImpact.VeryBearish, 14),
		new NewsEvent("BRK executives charged with embezzling HUD funds", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] SLT_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Saltlake acquires $600M suburban office portfolio", NewsImpact.VeryBullish, 12),
		new NewsEvent("SLT signs anchor tenant for flagship mixed-use complex", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("Saltlake Holdings reports 30% FFO growth this year", NewsImpact.Bullish, 8),
		new NewsEvent("SLT suburban retail centers hit 98% occupancy", NewsImpact.Bullish, 9),
		new NewsEvent("Saltlake completes profitable asset disposition", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("SLT renews major tenant lease for 10-year term", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Saltlake breaks ground on new strip mall project", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SLT raises quarterly dividend by 4%", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Saltlake wins zoning approval for expansion site", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SLT suburban market shows strong rental demand", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Saltlake loses mid-size tenant to competitor complex", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SLT property taxes increase in key suburban county", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Saltlake faces rising maintenance costs on older units", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("SLT new development timeline pushed back 2 months", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes Saltlake cap rates compressing", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("SLT anchor tenant files bankruptcy, vacates space", NewsImpact.Bearish, 9),
		new NewsEvent("Saltlake suburban vacancy rate spikes to 18%", NewsImpact.Bearish, 8),
		new NewsEvent("SLT forced to cut dividend amid cash flow decline", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("Saltlake caught falsifying occupancy reports to lenders", NewsImpact.VeryBearish, 13),
		new NewsEvent("SLT defaults on $200M commercial mortgage loan", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] HVN_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Haven Estates sells out $1B luxury tower in 48 hours", NewsImpact.VeryBullish, 12),
		new NewsEvent("HVN signs deal to develop waterfront luxury resort", NewsImpact.VeryBullish, 13),
		// Bullish (3)
		new NewsEvent("Haven Estates profit margins hit industry-high 35%", NewsImpact.Bullish, 8),
		new NewsEvent("HVN penthouse sells for record $28M in pre-sale", NewsImpact.Bullish, 9),
		new NewsEvent("Haven Estates expands into Miami luxury market", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("HVN wins architectural design award for new tower", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Haven Estates featured in luxury lifestyle magazine", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("HVN pre-sales exceed expectations for new project", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Haven Estates partners with celebrity interior designer", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("HVN adds smart-home tech package to all new units", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Haven Estates condo project delayed by weather", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("HVN luxury market shows slight cooling in demand", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Haven Estates faces construction cost overrun of 8%", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("HVN buyer cancellations tick up in latest quarter", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst warns luxury segment may be peaking", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("Haven Estates hit with defective construction suit", NewsImpact.Bearish, 8),
		new NewsEvent("HVN luxury condo prices drop 15% in market slump", NewsImpact.Bearish, 9),
		new NewsEvent("Haven Estates loses high-profile buyer over scandal", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("HVN tower evacuated after structural integrity fears", NewsImpact.VeryBearish, 14),
		new NewsEvent("Haven Estates CEO indicted for tax fraud scheme", NewsImpact.VeryBearish, 12),
	};

	private static readonly NewsEvent[] DIM_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Diamond Mile signs global deal with major retailer", NewsImpact.VeryBullish, 12),
		new NewsEvent("DIM collab with A-list rapper sells out in minutes", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("Diamond Mile Fashion revenue up 55% this quarter", NewsImpact.Bullish, 8),
		new NewsEvent("DIM opens flagship stores in Tokyo and London", NewsImpact.Bullish, 9),
		new NewsEvent("Diamond Mile named Brand of the Year by Vogue", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("DIM new seasonal collection receives strong reviews", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Diamond Mile gains 200K Instagram followers in a week", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("DIM secures placement in upcoming music video", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Diamond Mile launches exclusive online-only drop", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("DIM hires top creative director from rival brand", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Diamond Mile faces backlash over pricing increase", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("DIM latest drop receives mixed fashion press reviews", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Diamond Mile shipping delays frustrate customers", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("DIM brand mentioned in counterfeit ring bust", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Streetwear trend shifts away from Diamond Mile style", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("DIM accused of using sweatshop labor overseas", NewsImpact.Bearish, 9),
		new NewsEvent("Diamond Mile hit with trademark infringement lawsuit", NewsImpact.Bearish, 8),
		new NewsEvent("DIM revenue drops 20% as brand relevance fades", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("Diamond Mile founder exposed in money laundering probe", NewsImpact.VeryBearish, 13),
		new NewsEvent("DIM massive product recall over toxic fabric dyes", NewsImpact.VeryBearish, 12),
	};

	private static readonly NewsEvent[] VLV_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Velvet Lounge acquires rival nightclub chain for $300M", NewsImpact.VeryBullish, 12),
		new NewsEvent("VLV signs residency deal with world-famous DJ", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("Velvet Lounge Group revenue soars 40% year over year", NewsImpact.Bullish, 8),
		new NewsEvent("VLV opens three new premium venues in major cities", NewsImpact.Bullish, 7),
		new NewsEvent("Velvet Lounge wins Best Nightlife Brand award", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("VLV launches VIP membership program, strong sign-ups", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Velvet Lounge partners with premium spirits brand", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("VLV weekend revenue per venue up 12% this quarter", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Celebrity spotted at VLV opening, media coverage", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Velvet Lounge adds rooftop bar concept to two venues", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("VLV faces noise complaints at downtown location", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Velvet Lounge staff shortages impact weekend service", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("VLV liquor license renewal delayed by city council", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Competitor opens trendy bar next to VLV flagship", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Velvet Lounge Yelp ratings slip at two locations", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("VLV patron injured in altercation, sues for $5M", NewsImpact.Bearish, 8),
		new NewsEvent("Velvet Lounge fails health inspection at 3 venues", NewsImpact.Bearish, 9),
		new NewsEvent("VLV revenue drops 25% amid nightlife downturn", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("Fatal incident at Velvet Lounge venue, shut down", NewsImpact.VeryBearish, 14),
		new NewsEvent("VLV raided for drug distribution through venues", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] ROY_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Royal Imports lands exclusive US deal for supercar brand", NewsImpact.VeryBullish, 12),
		new NewsEvent("ROY annual revenue smashes $1B for the first time", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("Royal Imports opens mega showroom in Beverly Hills", NewsImpact.Bullish, 8),
		new NewsEvent("ROY sells out allocation of limited-edition hypercar", NewsImpact.Bullish, 9),
		new NewsEvent("Royal Imports profit up 38% on strong luxury demand", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("ROY adds electric luxury brand to import lineup", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Royal Imports hosts exclusive auto showcase event", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("ROY celebrity client endorsement boosts brand image", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Royal Imports online configurator drives pre-orders", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("ROY hires luxury brand marketing veteran as CMO", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Royal Imports faces shipping delays on European cars", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("ROY import tariff increase cuts into profit margins", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Royal Imports loses exclusive rights for one brand", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("ROY customer complaints rise over service quality", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Luxury car demand softens in ROY key metro markets", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("ROY imports found with odometer fraud, lawsuit filed", NewsImpact.Bearish, 9),
		new NewsEvent("Royal Imports revenue drops as recession fears mount", NewsImpact.Bearish, 8),
		new NewsEvent("ROY loses dealer license in two states", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("Royal Imports busted for importing stolen vehicles", NewsImpact.VeryBearish, 14),
		new NewsEvent("ROY CEO arrested for customs fraud and tax evasion", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] BZZ_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("BuzzCoin Exchange volume hits $2B in single day", NewsImpact.VeryBullish, 10),
		new NewsEvent("BZZ secures money transmitter license in all 50 states", NewsImpact.VeryBullish, 11),
		// Bullish (3)
		new NewsEvent("BuzzCoin adds institutional trading desk product", NewsImpact.Bullish, 7),
		new NewsEvent("BZZ user base surges past 2 million active traders", NewsImpact.Bullish, 8),
		new NewsEvent("BuzzCoin Exchange launches futures trading platform", NewsImpact.Bullish, 6),
		// SlightlyBullish (5)
		new NewsEvent("BZZ reduces trading fees to attract new users", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BuzzCoin adds 15 new altcoin trading pairs", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("BZZ mobile app gets 4.5 star rating after update", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("BuzzCoin partners with payment processor for fiat", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("BZZ featured in fintech startup spotlight article", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("BuzzCoin faces slow withdrawal complaints from users", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BZZ trading volume dips 20% amid market lull", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("BuzzCoin API goes down for 4 hours during peak", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("BZZ competitor launches with lower fees and bonuses", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("BuzzCoin delists three tokens amid low liquidity", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("BZZ exchange hacked, $30M in crypto assets stolen", NewsImpact.Bearish, 9),
		new NewsEvent("SEC subpoenas BuzzCoin over unregistered securities", NewsImpact.Bearish, 8),
		new NewsEvent("BuzzCoin freezes withdrawals citing liquidity issues", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("BZZ caught operating as unregistered broker-dealer", NewsImpact.VeryBearish, 13),
		new NewsEvent("BuzzCoin insolvent, user funds missing from reserves", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] SNK_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Sneaker Flip raises $150M in Series C funding round", NewsImpact.VeryBullish, 11),
		new NewsEvent("SNK partners with Nike for exclusive resale platform", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("Sneaker Flip GMV surpasses $500M milestone", NewsImpact.Bullish, 8),
		new NewsEvent("SNK launches authentication center, boosts trust", NewsImpact.Bullish, 7),
		new NewsEvent("Sneaker Flip expands to Europe and Asia markets", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("SNK app downloads surge after celebrity endorsement", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Sneaker Flip adds streetwear apparel category", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("SNK seller satisfaction rating hits all-time high", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Sneaker Flip featured on business podcast spotlight", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("SNK reduces seller fees to boost marketplace volume", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Sneaker Flip faces complaints about slow payouts", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("SNK counterfeit sneaker slips past authentication", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("Sneaker resale market softens, SNK volume dips", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("SNK shipping partner raises rates, margins squeezed", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Competitor StockX undercuts Sneaker Flip on fees", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("SNK sued for selling counterfeit goods as authentic", NewsImpact.Bearish, 8),
		new NewsEvent("Sneaker Flip data breach exposes 500K user records", NewsImpact.Bearish, 9),
		new NewsEvent("SNK burns through cash, raises going concern doubt", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("FTC sues Sneaker Flip for deceptive trade practices", NewsImpact.VeryBearish, 13),
		new NewsEvent("SNK founders caught insider trading their own stock", NewsImpact.VeryBearish, 12),
	};

	private static readonly NewsEvent[] MLT_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("MeltDown signs 200-truck franchise expansion deal", NewsImpact.VeryBullish, 12),
		new NewsEvent("MLT acquired by major food conglomerate for $250M", NewsImpact.VeryBullish, 14),
		// Bullish (3)
		new NewsEvent("MeltDown Ice Cream revenue up 50% on summer surge", NewsImpact.Bullish, 7),
		new NewsEvent("MLT launches viral TikTok flavor, sales explode", NewsImpact.Bullish, 8),
		new NewsEvent("MeltDown wins Best Food Truck Franchise award", NewsImpact.Bullish, 6),
		// SlightlyBullish (5)
		new NewsEvent("MLT opens 10 new truck locations this quarter", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MeltDown introduces catering service for events", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MLT featured on popular food review YouTube channel", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("MeltDown customer loyalty program hits 100K members", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MLT partners with delivery app for ice cream orders", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("MeltDown faces rising dairy ingredient costs", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MLT seasonal sales dip during winter months", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MeltDown truck breaks down at major festival event", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("MLT faces franchise dispute with three operators", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Competitor opens ice cream trucks near MLT spots", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("MeltDown Ice Cream recalled over contamination scare", NewsImpact.Bearish, 9),
		new NewsEvent("MLT hit with health code violations at 12 trucks", NewsImpact.Bearish, 8),
		new NewsEvent("MeltDown franchisees file class-action over fees", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("MLT customers hospitalized from tainted product batch", NewsImpact.VeryBearish, 14),
		new NewsEvent("MeltDown founder arrested for franchise fraud scheme", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] WRK_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("WorkAroundIt reaches 5 million active gig workers", NewsImpact.VeryBullish, 11),
		new NewsEvent("WRK raises $300M in funding at $2B valuation", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("WorkAroundIt revenue grows 65% year over year", NewsImpact.Bullish, 8),
		new NewsEvent("WRK expands to 100 new cities nationwide", NewsImpact.Bullish, 7),
		new NewsEvent("WorkAroundIt launches B2B enterprise staffing tier", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("WRK app redesign boosts user engagement by 25%", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("WorkAroundIt adds instant pay feature for workers", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("WRK partners with temp agency for seasonal demand", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("WorkAroundIt gig satisfaction survey shows 4.2 stars", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("WRK featured in Forbes startup spotlight column", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("WorkAroundIt faces complaints about low gig pay", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("WRK user growth slows as market becomes saturated", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("WorkAroundIt app outage disrupts thousands of gigs", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("WRK increases service fees, worker pushback grows", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Competitor Taskrabbit gains share in WRK key market", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("WRK sued for misclassifying workers as contractors", NewsImpact.Bearish, 9),
		new NewsEvent("WorkAroundIt burns $50M in cash with no profit path", NewsImpact.Bearish, 8),
		new NewsEvent("State labor board rules against WRK gig model", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("DOL launches investigation into WorkAroundIt labor", NewsImpact.VeryBearish, 13),
		new NewsEvent("WRK caught skimming gig worker tips, CEO resigns", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] IRN_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("Iron Gate wins $900M embassy protection contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("IRN selected for classified government operations deal", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("Iron Gate Security revenue jumps 42% this quarter", NewsImpact.Bullish, 8),
		new NewsEvent("IRN expands operations to Middle East and Africa", NewsImpact.Bullish, 9),
		new NewsEvent("Iron Gate signs multi-year Fortune 500 security deal", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("IRN hires former Special Forces commander as VP", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("Iron Gate adds cybersecurity division to services", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("IRN wins corporate campus security contract", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("Iron Gate completes advanced training facility build", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("IRN receives favorable industry analyst review", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("Iron Gate loses small municipal security contract", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("IRN faces higher insurance premiums this year", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("Iron Gate employee turnover rate rises to 22%", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("IRN bid rejected for state prison security deal", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Competitor undercuts Iron Gate on corporate bids", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("IRN operative involved in civilian incident overseas", NewsImpact.Bearish, 9),
		new NewsEvent("Iron Gate sued for excessive force by former client", NewsImpact.Bearish, 8),
		new NewsEvent("IRN loses government clearance for key personnel", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("Iron Gate contractors massacre civilians, global outcry", NewsImpact.VeryBearish, 14),
		new NewsEvent("IRN CEO indicted for illegal arms dealing charges", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] MED_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("MediQuick acquired by hospital chain for $700M", NewsImpact.VeryBullish, 13),
		new NewsEvent("MED wins exclusive insurance network for 10M members", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("MediQuick opens 50 new clinics across 12 states", NewsImpact.Bullish, 8),
		new NewsEvent("MED patient volume up 35% as flu season peaks", NewsImpact.Bullish, 7),
		new NewsEvent("MediQuick launches telehealth platform, huge demand", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("MED adds dental and vision services at 10 locations", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MediQuick patient satisfaction scores hit 4.7 stars", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("MED signs contract with local employer for wellness", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("MediQuick hires experienced healthcare ops director", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("MED wait times reduced to under 15 minutes average", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("MediQuick faces staffing shortages at rural clinics", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("MED insurance reimbursement rates decline slightly", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("MediQuick clinic opening delayed by permit issues", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("MED faces rising malpractice insurance premiums", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Competitor CityMD opens clinic next to MediQuick", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("MediQuick sued for misdiagnosis at multiple clinics", NewsImpact.Bearish, 8),
		new NewsEvent("MED fails state health department inspection audit", NewsImpact.Bearish, 9),
		new NewsEvent("MediQuick revenue drops as patient visits decline", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("MED patient dies from medication error, wrongful death", NewsImpact.VeryBearish, 14),
		new NewsEvent("MediQuick caught billing insurance for fake visits", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] LOG_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("LogiTrack wins $400M Amazon last-mile delivery deal", NewsImpact.VeryBullish, 12),
		new NewsEvent("LOG acquires rival fleet, becomes top-5 US carrier", NewsImpact.VeryBullish, 13),
		// Bullish (3)
		new NewsEvent("LogiTrack Freight revenue up 30% on shipping boom", NewsImpact.Bullish, 8),
		new NewsEvent("LOG adds 500 new trucks to its long-haul fleet", NewsImpact.Bullish, 7),
		new NewsEvent("LogiTrack secures exclusive retail chain contract", NewsImpact.Bullish, 9),
		// SlightlyBullish (5)
		new NewsEvent("LOG implements fuel-saving route optimization tech", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("LogiTrack driver retention rate improves to 85%", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("LOG opens new distribution hub in central US", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("LogiTrack wins regional Carrier of the Year award", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("LOG signs small cross-border shipping contract", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("LogiTrack faces rising diesel fuel cost pressures", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("LOG driver shortage forces route cancellations", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("LogiTrack loses regional contract to cheaper carrier", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("LOG fleet maintenance costs rise 10% this quarter", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("New trucking regulation increases LOG compliance cost", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("LogiTrack truck involved in fatal highway accident", NewsImpact.Bearish, 9),
		new NewsEvent("LOG fined by DOT for safety violations on 30 trucks", NewsImpact.Bearish, 8),
		new NewsEvent("LogiTrack freight rates collapse amid shipping glut", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("LOG drivers strike shuts down entire fleet operation", NewsImpact.VeryBearish, 13),
		new NewsEvent("LogiTrack CEO arrested for falsifying safety records", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] NXS_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("NexusTech AI model outperforms GPT in benchmarks", NewsImpact.VeryBullish, 11),
		new NewsEvent("NXS closes $500M funding round at $5B valuation", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("NexusTech signs enterprise AI deal with Fortune 100", NewsImpact.Bullish, 8),
		new NewsEvent("NXS AI platform gains 100K paid subscribers", NewsImpact.Bullish, 9),
		new NewsEvent("NexusTech featured as top AI startup by TechCrunch", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("NXS hires top AI researcher from Google DeepMind", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("NexusTech launches free tier, drives user adoption", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("NXS files patent for novel neural network approach", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("NexusTech demo wows audience at AI conference", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("NXS partners with cloud provider for GPU access", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("NexusTech burns $20M per month with no profit", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("NXS AI model shows bias issues in testing report", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("NexusTech product launch delayed by 2 months", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("NXS loses key engineer to competitor OpenAI", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst questions NexusTech path to profitability", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("NXS accused of training AI on copyrighted data", NewsImpact.Bearish, 8),
		new NewsEvent("NexusTech AI generates harmful content, PR crisis", NewsImpact.Bearish, 9),
		new NewsEvent("NXS fails to meet revenue projections by wide margin", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("NexusTech AI causes major incident, faces lawsuits", NewsImpact.VeryBearish, 13),
		new NewsEvent("NXS caught fabricating benchmark results, CEO fired", NewsImpact.VeryBearish, 14),
	};

	private static readonly NewsEvent[] QBT_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("QuBit achieves quantum supremacy on 1000-qubit chip", NewsImpact.VeryBullish, 14),
		new NewsEvent("QBT wins $1B government quantum research contract", NewsImpact.VeryBullish, 13),
		// Bullish (3)
		new NewsEvent("QuBit Computing publishes breakthrough error correction", NewsImpact.Bullish, 9),
		new NewsEvent("QBT partners with pharma giant for drug discovery", NewsImpact.Bullish, 8),
		new NewsEvent("QuBit secures exclusive deal with national lab", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("QBT hires Nobel laureate physicist as chief scientist", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("QuBit opens new quantum research lab in Boston", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("QBT cloud quantum access waitlist hits 10K users", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("QuBit files patent for novel qubit architecture", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("QBT featured in Nature journal quantum computing issue", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("QuBit quantum chip yields below target this batch", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("QBT R&D costs balloon, years from commercialization", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("QuBit loses researcher to well-funded IBM quantum lab", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("QBT prototype shows decoherence issues in testing", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst questions QuBit timeline to market product", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("QBT burns through $100M in funding with no product", NewsImpact.Bearish, 8),
		new NewsEvent("QuBit quantum advantage claims disputed by peers", NewsImpact.Bearish, 9),
		new NewsEvent("QBT key patent application rejected by patent office", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("QuBit caught faking quantum computing demonstrations", NewsImpact.VeryBearish, 14),
		new NewsEvent("QBT co-founder sued for stealing IP from former lab", NewsImpact.VeryBearish, 13),
	};

	private static readonly NewsEvent[] CYB_News = new NewsEvent[]
	{
		// VeryBullish (2)
		new NewsEvent("CyberVault wins $800M federal cybersecurity contract", NewsImpact.VeryBullish, 13),
		new NewsEvent("CYB stops nation-state attack, gets global acclaim", NewsImpact.VeryBullish, 12),
		// Bullish (3)
		new NewsEvent("CyberVault revenue up 50% as breaches surge globally", NewsImpact.Bullish, 8),
		new NewsEvent("CYB launches next-gen zero-trust security platform", NewsImpact.Bullish, 9),
		new NewsEvent("CyberVault signs 20 new enterprise clients this month", NewsImpact.Bullish, 7),
		// SlightlyBullish (5)
		new NewsEvent("CYB receives top rating from Gartner security report", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CyberVault hires former NSA director as advisor", NewsImpact.SlightlyBullish, 3),
		new NewsEvent("CYB threat intelligence feed adopted by Fortune 500", NewsImpact.SlightlyBullish, 5),
		new NewsEvent("CyberVault opens new SOC center in Virginia", NewsImpact.SlightlyBullish, 4),
		new NewsEvent("CYB achieves FedRAMP High authorization", NewsImpact.SlightlyBullish, 3),
		// SlightlyBearish (5)
		new NewsEvent("CyberVault faces talent war, key engineers poached", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("CYB product update causes false positive alerts spike", NewsImpact.SlightlyBearish, 5),
		new NewsEvent("CyberVault loses mid-market client to cheaper rival", NewsImpact.SlightlyBearish, 3),
		new NewsEvent("CYB sales cycle lengthening as budgets tighten", NewsImpact.SlightlyBearish, 4),
		new NewsEvent("Analyst notes CyberVault growth rate decelerating", NewsImpact.SlightlyBearish, 3),
		// Bearish (3)
		new NewsEvent("CYB client suffers breach despite CyberVault tools", NewsImpact.Bearish, 9),
		new NewsEvent("CyberVault itself gets hacked, internal data leaked", NewsImpact.Bearish, 8),
		new NewsEvent("CYB revenue misses estimates, guidance lowered", NewsImpact.Bearish, 7),
		// VeryBearish (2)
		new NewsEvent("CyberVault caught selling client data to third parties", NewsImpact.VeryBearish, 14),
		new NewsEvent("CYB executive arrested for corporate espionage", NewsImpact.VeryBearish, 13),
	};

	private static readonly Dictionary<string, NewsEvent[]> CompanyNews = new Dictionary<string, NewsEvent[]>
	{
		{ "HYL", HYL_News },
		{ "MCR", MCR_News },
		{ "BLU", BLU_News },
		{ "GRN", GRN_News },
		{ "NVD", NVD_News },
		{ "PPR", PPR_News },
		{ "SWP", SWP_News },
		{ "DLV", DLV_News },
		{ "CRB", CRB_News },
		{ "PHX", PHX_News },
		{ "APEX", APEX_News },
		{ "SYNC", SYNC_News },
		{ "DATA", DATA_News },
		{ "CHIP", CHIP_News },
		{ "NEON", NEON_News },
		{ "BYTE", BYTE_News },
		{ "COAL", COAL_News },
		{ "WIND", WIND_News },
		{ "FUEL", FUEL_News },
		{ "NUKE", NUKE_News },
		{ "VOLT", VOLT_News },
		{ "CURE", CURE_News },
		{ "PILL", PILL_News },
		{ "ROBO", ROBO_News },
		{ "GENE", GENE_News },
		{ "VAXX", VAXX_News },
		{ "MALL", MALL_News },
		{ "FOOD", FOOD_News },
		{ "SHOP", SHOP_News },
		{ "BREW", BREW_News },
		{ "DRIP", DRIP_News },
		{ "FILM", FILM_News },
		{ "MEME", MEME_News },
		{ "STRM", STRM_News },
		{ "BUZZ", BUZZ_News },
		{ "BANK", BANK_News },
		{ "COIN", COIN_News },
		{ "SAFE", SAFE_News },
		{ "LEND", LEND_News },
		{ "BOLT", BOLT_News },
		{ "HAUL", HAUL_News },
		{ "WELD", WELD_News },
		{ "GEAR", GEAR_News },
		{ "WING", WING_News },
		{ "SHIP", SHIP_News },
		{ "RIDE", RIDE_News },
		{ "FARM", FARM_News },
		{ "FERT", FERT_News },
		{ "GRUB", GRUB_News },
		{ "HAWK", HAWK_News },
		{ "SPYR", SPYR_News },
		{ "TANK", TANK_News },
		{ "DOGE", DOGE_News },
		{ "MOON", MOON_News },
		{ "RUGP", RUGP_News },
		{ "MDF", MDF_News },
		{ "TCH", TCH_News },
		{ "KLR", KLR_News },
		{ "VPR", VPR_News },
		{ "BRK", BRK_News },
		{ "SLT", SLT_News },
		{ "HVN", HVN_News },
		{ "DIM", DIM_News },
		{ "VLV", VLV_News },
		{ "ROY", ROY_News },
		{ "BZZ", BZZ_News },
		{ "SNK", SNK_News },
		{ "MLT", MLT_News },
		{ "WRK", WRK_News },
		{ "IRN", IRN_News },
		{ "MED", MED_News },
		{ "LOG", LOG_News },
		{ "NXS", NXS_News },
		{ "QBT", QBT_News },
		{ "CYB", CYB_News }
	};

	public static NewsEvent GetRandomNewsForStock(string symbol)
	{
		if (CompanyNews.TryGetValue(symbol, out var news))
		{
			return news[_rng.Next(news.Length)];
		}
		return null;
	}

	public static NewsEvent GetRandomMarketWideNews()
	{
		return MarketWideNews[_rng.Next(MarketWideNews.Length)];
	}

	public static float GetTrendForImpact(NewsImpact impact)
	{
		float result = impact switch
		{
			NewsImpact.VeryBullish => 2.5f + (float)_rng.NextDouble() * 2.5f,
			NewsImpact.Bullish => 1f + (float)_rng.NextDouble() * 1.5f,
			NewsImpact.SlightlyBullish => 0.3f + (float)_rng.NextDouble() * 0.7f,
			NewsImpact.Neutral => ((float)_rng.NextDouble() - 0.5f) * 0.5f,
			NewsImpact.SlightlyBearish => 0f - (0.3f + (float)_rng.NextDouble() * 0.7f),
			NewsImpact.Bearish => 0f - (1f + (float)_rng.NextDouble() * 1.5f),
			NewsImpact.VeryBearish => 0f - (2.5f + (float)_rng.NextDouble() * 2.5f),
			_ => 0f,
		};
		return result;
	}
}
