using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "SelectTransformEntityData")]
	public class SelectTransformEntity : SelectPropertyEntity
	{
		protected readonly int Property_Out = Frosty.Hash.Fnv1.HashString("Out");

		public new dynamic Data => data;
		public override string DisplayName => "SelectTransform";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get
			{
				List<ConnectionDesc> outProperties = new List<ConnectionDesc>();
				outProperties.AddRange(base.Properties);
				outProperties.Add(new ConnectionDesc("Out", Direction.Out));
				return outProperties;
			}
		}

		protected List<Property<dynamic>> inProperties = new List<Property<dynamic>>();
		protected Property<dynamic> outProperty;
		protected List<Event<InputEvent>> selectEvents = new List<Event<InputEvent>>();

		public SelectTransformEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
			SetFlags(EntityFlags.HasLogic);
			for (int i = 0; i < Data.Inputs.Count; i++)
            {
				int selectEvent = Frosty.Hash.Fnv1.HashString($"Select{i} {inData.Inputs[i]}");
				int hash = Frosty.Hash.Fnv1.HashString($"In{i} {Data.Inputs[i]}");

				inProperties.Add(new Property<dynamic>(this, hash, EbxHelper.Create("LinearTransform")).WithEbxType("LinearTransform"));
				selectEvents.Add(new Event<InputEvent>(this, selectEvent));
			}

			outProperty = new Property<dynamic>(this, Property_Out).WithEbxType("LinearTransform");
		}

        public override void OnPropertyChanged(int propertyHash)
        {
			int index = inProperties.FindIndex(p => p.NameHash == propertyHash);
			if (index != -1)
			{
				outProperty.Value = inProperties[inputSelectProperty.Value].Value;
				return;
			}
			else if (propertyHash == inputSelectProperty.NameHash)
			{
				outProperty.Value = inProperties[inputSelectProperty.Value].Value;
			}

            base.OnPropertyChanged(propertyHash);
        }

		public override void OnEvent(int eventHash)
		{
			int eventIndex = selectEvents.FindIndex(e => e.NameHash == eventHash);
			if (eventIndex != -1)
			{
				inputSelectProperty.Value = eventIndex;
				return;
			}

			base.OnEvent(eventHash);
		}
	}
}
