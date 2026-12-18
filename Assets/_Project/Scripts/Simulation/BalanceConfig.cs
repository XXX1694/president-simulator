using UnityEngine;

namespace PresidentSimulator.Simulation
{
    [CreateAssetMenu(menuName = "President Simulator/Balance Config", fileName = "BalanceConfig")]
    public sealed class BalanceConfig : ScriptableObject
    {
        [Header("Term")]
        [SerializeField, Min(1)] private int _termLengthMonths = 48;
        [SerializeField] private int _startYear = 2027;

        [Header("Policy limits")]
        [SerializeField, Range(0f, 1f)] private float _defaultTaxRate = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _defaultSpendingRate = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _minTaxRate = 0.05f;
        [SerializeField, Range(0f, 1f)] private float _maxTaxRate = 0.4f;
        [SerializeField, Range(0f, 1f)] private float _minSpendingRate = 0.05f;
        [SerializeField, Range(0f, 1f)] private float _maxSpendingRate = 0.4f;

        [Header("Economy (annual rates)")]
        [SerializeField] private float _baseAnnualGrowth = 0.015f;
        [SerializeField] private float _investmentGrowthFactor = 0.5f;
        [SerializeField] private float _neutralTaxRate = 0.15f;
        [SerializeField] private float _taxGrowthDrag = 0.25f;
        [SerializeField] private float _debtAnnualInterest = 0.08f;
        [SerializeField] private float _shockBaseAmplitude = 0.01f;
        [SerializeField] private float _shockAmplitudePerYear = 0.01f;

        [Header("Inflation (annual rates)")]
        [SerializeField, Range(0f, 0.3f)] private float _baseInflation = 0.045f;
        [SerializeField, Min(0f)] private float _deficitInflation = 0.3f;
        [SerializeField, Min(0f)] private float _surplusDisinflation = 0.2f;
        [SerializeField, Min(0f)] private float _overheatInflation = 0.8f;
        [SerializeField, Range(0f, 0.3f)] private float _potentialGrowth = 0.045f;
        [SerializeField, Range(0f, 0.1f)] private float _loanInflation = 0.005f;
        [SerializeField, Range(0f, 1f)] private float _inflationInertia = 0.2f;
        [SerializeField, Range(0f, 1f)] private float _inflationInertiaDown = 0.1f;
        [SerializeField, Min(0f)] private float _impulseInflation = 0.8f;
        [SerializeField, Min(1)] private int _impulseMemoryMonths = 24;
        [SerializeField, Range(0f, 0.3f)] private float _toleratedInflation = 0.06f;
        [SerializeField, Min(0f)] private float _inflationApprovalPenaltyPerPoint = 1f;
        [SerializeField, Range(0f, 0.5f)] private float _highInflation = 0.1f;
        [SerializeField, Min(0f)] private float _inflationGrowthDrag = 0.15f;
        [SerializeField, Min(0f)] private float _inflationInterestPass = 1f;
        [SerializeField, Range(0f, 0.1f)] private float _minInflation = 0.005f;
        [SerializeField, Range(0.1f, 1f)] private float _maxInflation = 0.6f;

        [Header("Unemployment")]
        [SerializeField, Range(0f, 0.3f)] private float _naturalUnemployment = 0.06f;
        [SerializeField, Range(0f, 0.3f)] private float _trendGrowth = 0.03f;
        [SerializeField, Min(0f)] private float _okunFactor = 0.5f;
        [SerializeField, Min(0f)] private float _taxWedge = 0.15f;
        [SerializeField, Range(0f, 1f)] private float _unemploymentInertia = 0.12f;
        [SerializeField, Range(0f, 0.3f)] private float _toleratedUnemployment = 0.075f;
        [SerializeField, Min(0f)] private float _unemploymentApprovalPenaltyPerPoint = 0.8f;
        [SerializeField, Range(0f, 0.1f)] private float _minUnemployment = 0.02f;
        [SerializeField, Range(0.1f, 1f)] private float _maxUnemployment = 0.3f;

        [Header("Society")]
        [SerializeField, Range(0f, 1f)] private float _groupInertia = 0.2f;
        [SerializeField, Range(0f, 50f)] private float _groupMoodMargin = 5f;
        [SerializeField, Range(0f, 20f)] private float _groupStakeMargin = 1.5f;
        [SerializeField, Range(0f, 100f)] private float _maxGroupOffset = 40f;

        [Header("Approval (points per percent of GDP)")]
        [SerializeField] private float _baseApproval = 40f;
        [SerializeField] private float _socialApprovalPerPoint = 2f;
        [SerializeField] private float _taxApprovalPenaltyPerPoint = 1.2f;
        [SerializeField] private float _growthApprovalPerPoint = 2.5f;
        [SerializeField, Range(0f, 0.3f)] private float _growthSoftCap = 0.06f;
        [SerializeField, Min(0f)] private float _growthApprovalAboveCap = 0.5f;
        [SerializeField] private float _debtApprovalPenaltyPerPoint = 0.4f;
        [SerializeField] private float _secureArmyLevel = 30f;
        [SerializeField] private float _insecurityApprovalPenaltyPerPoint = 0.4f;
        [SerializeField, Range(0f, 1f)] private float _approvalInertia = 0.25f;
        [SerializeField, Range(0f, 1f)] private float _socialSoftCap = 0.1f;
        [SerializeField] private float _socialApprovalAboveCap = 0.25f;
        [SerializeField, Range(0f, 1f)] private float _taxCutApprovalShare = 0.5f;
        [SerializeField, Min(1)] private int _taxMemoryMonths = 12;
        [SerializeField] private float _approvalFatiguePerYear = 2.5f;
        [SerializeField, Range(0f, 1f)] private float _toleratedDeficit = 0.03f;
        [SerializeField, Range(0f, 1f)] private float _toleratedReserve = 0.12f;
        [SerializeField, Min(0f)] private float _reserveApprovalPenaltyPerPoint = 0.5f;
        [SerializeField] private float _deficitApprovalPenaltyPerPoint = 0.25f;
        [SerializeField, Range(0f, 1f)] private float _toleratedDebt = 0.1f;

        [Header("Difficulty")]
        [SerializeField] private float _easyApprovalBonus = 5f;
        [SerializeField] private float _hardApprovalPenalty = 12f;
        [SerializeField] private float _easyPressureMultiplier = 0.5f;
        [SerializeField] private float _hardPressureMultiplier = 1.5f;

        [Header("Army")]
        [SerializeField] private float _armyPerDefensePoint = 8f;
        [SerializeField, Range(0f, 1f)] private float _armyInertia = 0.15f;

        [Header("Diplomacy")]
        [SerializeField] private float _tradeGrowthBonus = 0.004f;
        [SerializeField] private float _securityArmyBonus = 8f;
        [SerializeField, Range(-100, 100)] private int _tradeRelationRequired = 30;
        [SerializeField, Range(-100, 100)] private int _securityRelationRequired = 50;
        [SerializeField, Min(0)] private int _treatyRelationGain = 5;
        [SerializeField, Range(0f, 0.1f)] private float _aidCostShare = 0.008f;
        [SerializeField, Min(1f)] private double _referenceGdpBillions = 260d;
        [SerializeField, Min(0)] private int _aidRelationGain = 10;
        [SerializeField, Min(0f)] private float _pressureApprovalGain = 1.5f;
        [SerializeField, Min(0f)] private float _hostileGrowthPenalty = 0.008f;
        [SerializeField, Min(0f)] private float _hostileSecurityDemand = 10f;
        [SerializeField, Min(0)] private int _pressureRelationLoss = 15;

        [Header("Research")]
        [SerializeField, Min(0f)] private float _researchBasePoints = 1f;
        [SerializeField, Min(0f)] private float _researchPointsPerSpendingPoint = 0.5f;

        [Header("Events")]
        [SerializeField, Min(1)] private int _eventIntervalMonths = 2;

        [Header("Laws")]
        [SerializeField, Min(1)] private int _lawIntervalMonths = 6;

        [Header("Army orders")]
        [SerializeField, Range(0f, 0.1f)] private float _drillsCostShare = 0.002f;
        [SerializeField, Min(0f)] private float _drillsArmyGain = 3f;
        [SerializeField, Range(0f, 0.1f)] private float _rearmCostShare = 0.008f;
        [SerializeField, Min(0f)] private float _rearmArmyGain = 10f;
        [SerializeField, Min(1)] private int _rearmCooldownMonths = 6;
        [SerializeField, Min(0f)] private float _downsizeArmyLoss = 8f;
        [SerializeField, Range(0f, 0.1f)] private float _downsizeRefundShare = 0.004f;
        [SerializeField, Min(0f)] private float _downsizeApprovalLoss = 2f;
        [SerializeField, Min(0f)] private float _drillsReadinessGain = 20f;
        [SerializeField, Range(0f, 0.1f)] private float _paradeCostShare = 0.003f;
        [SerializeField, Min(0f)] private float _paradeApprovalGain = 2f;
        [SerializeField, Min(0f)] private float _paradeReadinessLoss = 10f;
        [SerializeField, Range(0f, 100f)] private float _paradeMinArmy = 40f;
        [SerializeField, Min(1)] private int _paradeCooldownMonths = 12;

        [Header("Army readiness and deployment")]
        [SerializeField, Range(0f, 100f)] private float _baseReadiness = 50f;
        [SerializeField, Range(0f, 1f)] private float _readinessInertia = 0.15f;
        [SerializeField, Range(0f, 1f)] private float _readinessSwing = 0.4f;
        [SerializeField, Range(0f, 0.1f)] private float _deployCostShare = 0.002f;
        [SerializeField, Min(0f)] private float _deployCrisisBonus = 15f;
        [SerializeField, Min(0)] private int _deployRelationLoss = 2;
        [SerializeField, Range(0f, 1f)] private float _deployedHostileDemandShare = 0.5f;

        [Header("State loan")]
        [SerializeField, Range(0f, 0.5f)] private float _loanShare = 0.05f;
        [SerializeField, Range(0f, 1f)] private float _loanPremium = 0.12f;
        [SerializeField, Min(1)] private int _loanTermMonths = 12;

        [Header("Intelligence")]
        [SerializeField, Range(0f, 0.1f)] private float _forecastCostShare = 0.001f;
        [SerializeField, Range(0f, 0.1f)] private float _counterIntelCostShare = 0.003f;
        [SerializeField, Min(0f)] private float _counterIntelArmyBonus = 10f;
        [SerializeField, Min(1)] private int _counterIntelMonths = 6;
        [SerializeField, Range(0f, 0.1f)] private float _influenceCostShare = 0.004f;
        [SerializeField, Min(0)] private int _influenceRelationGain = 8;
        [SerializeField, Range(0f, 1f)] private float _influenceExposureChance = 0.25f;
        [SerializeField, Min(0)] private int _exposureRelationLoss = 10;
        [SerializeField, Min(0f)] private float _exposureApprovalLoss = 3f;

        [Header("Alerts")]
        [SerializeField, Min(0f)] private float _alertApprovalMargin = 10f;
        [SerializeField, Range(0f, 1f)] private float _alertDebtMargin = 0.2f;
        [SerializeField, Min(1)] private int _alertMonthsLeft = 12;
        [SerializeField, Range(-100, 0)] private int _alertHostileRelation = -30;

        [Header("World market")]
        [SerializeField, Min(6)] private int _marketMinPeriodMonths = 30;
        [SerializeField, Min(6)] private int _marketMaxPeriodMonths = 42;
        [SerializeField, Range(0f, 0.1f)] private float _marketGrowthSwing = 0.035f;
        [SerializeField, Range(0f, 1f)] private float _marketPhaseThreshold = 0.33f;
        [SerializeField, Min(0f)] private float _slumpStimulusBoost = 6f;
        [SerializeField, Min(0f)] private float _boomInflationBoost = 2f;

        [Header("Research cost")]
        [SerializeField, Range(0f, 0.01f)] private float _researchCostPerPoint = 0.00025f;

        [Header("Triggered events")]
        [SerializeField, Range(0f, 1f)] private float _triggeredEventShare = 0.7f;
        [SerializeField, Min(0)] private int _triggeredEventCooldownMonths = 10;

        [Header("Election")]
        [SerializeField, Range(0f, 1f)] private float _electionMemoryWeight = 0.6f;
        [SerializeField, Min(1)] private int _electionRecentMonths = 12;
        [SerializeField, Range(0f, 1f)] private float _electionOutlookWeight = 0.25f;
        [SerializeField, Min(1)] private int _electionOutlookMonths = 6;

        [Header("Demand")]
        [SerializeField, Min(0f)] private float _deficitStimulus = 0.1f;
        [SerializeField, Range(0f, 0.1f)] private float _stimulusCap = 0.015f;
        [SerializeField, Min(0f)] private float _surplusDrag = 0.15f;

        [Header("Game over")]
        [SerializeField, Range(0f, 1f)] private float _bankruptcyDebtRatio = 0.6f;
        [SerializeField, Range(0f, 100f)] private float _oustedApproval = 20f;
        [SerializeField, Range(0f, 100f)] private float _reelectionApproval = 50f;

        public float BaseInflation => _baseInflation;
        public float DeficitInflation => _deficitInflation;
        public float SurplusDisinflation => _surplusDisinflation;
        public float OverheatInflation => _overheatInflation;
        public float PotentialGrowth => _potentialGrowth;
        public float LoanInflation => _loanInflation;
        public float InflationInertia => _inflationInertia;
        public float InflationInertiaDown => _inflationInertiaDown;
        public float ImpulseInflation => _impulseInflation;
        public int ImpulseMemoryMonths => _impulseMemoryMonths;
        public float ToleratedReserve => _toleratedReserve;
        public float ReserveApprovalPenaltyPerPoint => _reserveApprovalPenaltyPerPoint;
        public float ToleratedInflation => _toleratedInflation;
        public float InflationApprovalPenaltyPerPoint => _inflationApprovalPenaltyPerPoint;
        public float HighInflation => _highInflation;
        public float InflationGrowthDrag => _inflationGrowthDrag;
        public float InflationInterestPass => _inflationInterestPass;
        public float MinInflation => _minInflation;
        public float MaxInflation => _maxInflation;
        public float NaturalUnemployment => _naturalUnemployment;
        public float TrendGrowth => _trendGrowth;
        public float OkunFactor => _okunFactor;
        public float TaxWedge => _taxWedge;
        public float UnemploymentInertia => _unemploymentInertia;
        public float ToleratedUnemployment => _toleratedUnemployment;
        public float UnemploymentApprovalPenaltyPerPoint => _unemploymentApprovalPenaltyPerPoint;
        public float MinUnemployment => _minUnemployment;
        public float MaxUnemployment => _maxUnemployment;
        public float GroupInertia => _groupInertia;
        public float GroupMoodMargin => _groupMoodMargin;
        public float GroupStakeMargin => _groupStakeMargin;
        public float MaxGroupOffset => _maxGroupOffset;
        public int LawIntervalMonths => _lawIntervalMonths;
        public float DrillsCostShare => _drillsCostShare;
        public float DrillsArmyGain => _drillsArmyGain;
        public float RearmCostShare => _rearmCostShare;
        public float RearmArmyGain => _rearmArmyGain;
        public int RearmCooldownMonths => _rearmCooldownMonths;
        public float DownsizeArmyLoss => _downsizeArmyLoss;
        public float DownsizeRefundShare => _downsizeRefundShare;
        public float DownsizeApprovalLoss => _downsizeApprovalLoss;
        public float DrillsReadinessGain => _drillsReadinessGain;
        public float ParadeCostShare => _paradeCostShare;
        public float ParadeApprovalGain => _paradeApprovalGain;
        public float ParadeReadinessLoss => _paradeReadinessLoss;
        public float ParadeMinArmy => _paradeMinArmy;
        public int ParadeCooldownMonths => _paradeCooldownMonths;
        public float BaseReadiness => _baseReadiness;
        public float ReadinessInertia => _readinessInertia;
        public float ReadinessSwing => _readinessSwing;
        public float DeployCostShare => _deployCostShare;
        public float DeployCrisisBonus => _deployCrisisBonus;
        public int DeployRelationLoss => _deployRelationLoss;
        public float DeployedHostileDemandShare => _deployedHostileDemandShare;
        public float LoanShare => _loanShare;
        public float LoanPremium => _loanPremium;
        public int LoanTermMonths => _loanTermMonths;
        public float ForecastCostShare => _forecastCostShare;
        public float CounterIntelCostShare => _counterIntelCostShare;
        public float CounterIntelArmyBonus => _counterIntelArmyBonus;
        public int CounterIntelMonths => _counterIntelMonths;
        public float InfluenceCostShare => _influenceCostShare;
        public int InfluenceRelationGain => _influenceRelationGain;
        public float InfluenceExposureChance => _influenceExposureChance;
        public int ExposureRelationLoss => _exposureRelationLoss;
        public float ExposureApprovalLoss => _exposureApprovalLoss;
        public float AlertApprovalMargin => _alertApprovalMargin;
        public float AlertDebtMargin => _alertDebtMargin;
        public int AlertMonthsLeft => _alertMonthsLeft;
        public int AlertHostileRelation => _alertHostileRelation;
        public float TradeGrowthBonus => _tradeGrowthBonus;
        public float SecurityArmyBonus => _securityArmyBonus;
        public int TradeRelationRequired => _tradeRelationRequired;
        public int SecurityRelationRequired => _securityRelationRequired;
        public int TreatyRelationGain => _treatyRelationGain;
        public float AidCostShare => _aidCostShare;
        public double ReferenceGdpBillions => _referenceGdpBillions;
        public int AidRelationGain => _aidRelationGain;
        public float PressureApprovalGain => _pressureApprovalGain;
        public int PressureRelationLoss => _pressureRelationLoss;
        public int EventIntervalMonths => _eventIntervalMonths;
        public float ResearchBasePoints => _researchBasePoints;
        public float ResearchPointsPerSpendingPoint => _researchPointsPerSpendingPoint;
        public int TermLengthMonths => _termLengthMonths;
        public int StartYear => _startYear;
        public float DefaultTaxRate => _defaultTaxRate;
        public float DefaultSpendingRate => _defaultSpendingRate;
        public float MinTaxRate => _minTaxRate;
        public float MaxTaxRate => _maxTaxRate;
        public float MinSpendingRate => _minSpendingRate;
        public float MaxSpendingRate => _maxSpendingRate;
        public float BaseAnnualGrowth => _baseAnnualGrowth;
        public float InvestmentGrowthFactor => _investmentGrowthFactor;
        public float NeutralTaxRate => _neutralTaxRate;
        public float TaxGrowthDrag => _taxGrowthDrag;
        public float DebtAnnualInterest => _debtAnnualInterest;
        public float ShockBaseAmplitude => _shockBaseAmplitude;
        public float ShockAmplitudePerYear => _shockAmplitudePerYear;
        public float BaseApproval => _baseApproval;
        public float SocialApprovalPerPoint => _socialApprovalPerPoint;
        public float TaxApprovalPenaltyPerPoint => _taxApprovalPenaltyPerPoint;
        public float GrowthApprovalPerPoint => _growthApprovalPerPoint;
        public float GrowthSoftCap => _growthSoftCap;
        public float ElectionMemoryWeight => _electionMemoryWeight;
        public int ElectionRecentMonths => _electionRecentMonths;
        public float ElectionOutlookWeight => _electionOutlookWeight;
        public int ElectionOutlookMonths => _electionOutlookMonths;
        public int MarketMinPeriodMonths => _marketMinPeriodMonths;
        public int MarketMaxPeriodMonths => _marketMaxPeriodMonths;
        public float MarketGrowthSwing => _marketGrowthSwing;
        public float MarketPhaseThreshold => _marketPhaseThreshold;
        public float SlumpStimulusBoost => _slumpStimulusBoost;
        public float BoomInflationBoost => _boomInflationBoost;
        public float ResearchCostPerPoint => _researchCostPerPoint;
        public float TriggeredEventShare => _triggeredEventShare;
        public int TriggeredEventCooldownMonths => _triggeredEventCooldownMonths;
        public float DeficitStimulus => _deficitStimulus;
        public float StimulusCap => _stimulusCap;
        public float SurplusDrag => _surplusDrag;
        public float GrowthApprovalAboveCap => _growthApprovalAboveCap;
        public float DebtApprovalPenaltyPerPoint => _debtApprovalPenaltyPerPoint;
        public float SecureArmyLevel => _secureArmyLevel;
        public float InsecurityApprovalPenaltyPerPoint => _insecurityApprovalPenaltyPerPoint;
        public float ApprovalInertia => _approvalInertia;
        public float SocialSoftCap => _socialSoftCap;
        public float SocialApprovalAboveCap => _socialApprovalAboveCap;
        public float TaxCutApprovalShare => _taxCutApprovalShare;
        public int TaxMemoryMonths => _taxMemoryMonths;
        public float ApprovalFatiguePerYear => _approvalFatiguePerYear;
        public float ToleratedDeficit => _toleratedDeficit;
        public float DeficitApprovalPenaltyPerPoint => _deficitApprovalPenaltyPerPoint;
        public float ToleratedDebt => _toleratedDebt;
        public float EasyApprovalBonus => _easyApprovalBonus;
        public float HardApprovalPenalty => _hardApprovalPenalty;
        public float EasyPressureMultiplier => _easyPressureMultiplier;
        public float HardPressureMultiplier => _hardPressureMultiplier;
        public float HostileGrowthPenalty => _hostileGrowthPenalty;
        public float HostileSecurityDemand => _hostileSecurityDemand;
        public float ArmyPerDefensePoint => _armyPerDefensePoint;
        public float ArmyInertia => _armyInertia;
        public float BankruptcyDebtRatio => _bankruptcyDebtRatio;
        public float OustedApproval => _oustedApproval;
        public float ReelectionApproval => _reelectionApproval;
    }
}
