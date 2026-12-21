
using FrostySdk.Ebx;
using LevelEditorPlugin.Editors;
using LevelEditorPlugin.Library;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "FloatTrackData")]
	public class FloatTrack : PropertyTrackBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "FloatTrack";
		public override string Icon => "Images/Tracks/FloatTrack.png";
		public override object CurrentValue => currentValue;

		protected float currentValue;

		protected Property<float> sourceProperty;
		protected Property<float> targetProperty;

		public FloatTrack(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			if (Data.ExposePins)
			{
				if (Data.SourcePinId != 0)
				{
					sourceProperty = new Property<float>(owningTimeline, Data.SourcePinId, 0.0f);
				}
				if (Data.TargetPinId != 0)
				{
					targetProperty = new Property<float>(owningTimeline, Data.TargetPinId, 0.0f);
				}
			}
		}

        public override void Update(float elapsedTime)
        {
			dynamic curveData = LevelEditorPlugin.Editors.Utils.GetObjectAs(Data.CurveData, "CurveData");
			if (curveData.CurveType == EbxHelper.Enum("CurveType", "CurveType_Basic_Linear"))
			{
				currentValue = 0.0f;
				return;
			}
			else if (curveData.CurveType == EbxHelper.Enum("CurveType", "CurveType_Basic_Linear"))
			{
				currentValue = 1.0f;
				return;
			}
			else if (!GameProfile.IsGW1 && (curveData.CurveType == EbxHelper.Enum("CurveType", "CurveType_Basic_Linear")))
			{
				currentValue = curveData.Value[0];
				return;
			}
			else if (!GameProfile.IsGW1)
			{
				int index = -1;
				for (int i = 0; i < curveData.Time.Count; i++)
				{
					if (elapsedTime >= curveData.Time[i])
					{
						index = i;
					}
				}

				if (index + 1 >= curveData.Time.Count)
				{
					currentValue = curveData.Value[index];
				}
				else if (index == -1)
				{
					currentValue = curveData.Value[0];
				}
				else
				{
					float prevValue = curveData.Value[index];
					float nextValue = curveData.Value[index + 1];
					float prevTime = curveData.Time[index];
					float nextTime = curveData.Time[index + 1];

					currentValue = float.Lerp(prevValue, nextValue, (elapsedTime - prevTime) / (nextTime - prevTime));
				}
			}

            if (sourceProperty != null)
			{
				sourceProperty.Value = currentValue;
			}
        }
	}
}

