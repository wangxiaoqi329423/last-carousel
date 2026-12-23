using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

namespace Starfall
{
    // Rest space is in metres, forward is local -Z. The controller owns all translation.
    public sealed class StudentRig : MonoBehaviour
    {
        static readonly string[] names =
        {
            "Hips",
            "Spine",
            "Head",
            "Ponytail",
            "L thigh",
            "L calf",
            "L shoe",
            "R thigh",
            "R calf",
            "R shoe",
            "L sleeve",
            "L wrist",
            "R sleeve",
            "R wrist",
            "Pleats L",
            "Pleats R",
            "Hair ends"
        };
        static readonly int[] parents =
        {
            -1,
            0,
            1,
            2,
            0,
            4,
            5,
            0,
            7,
            8,
            1,
            10,
            1,
            12,
            0,
            0,
            3
        };
        static readonly V[] rest =
        {
            new V(-.009f, .843f, .017f),
            new V(-.009f, 1.005f, 0),
            new V(-.009f, 1.39f, 0),
            new V(.11f, 1.57f, .045f),
            new V(-.085f, .844f, .03f),
            new V(-.082f, .452f, .029f),
            new V(-.08f, .091f, .046f),
            new V(.064f, .844f, .03f),
            new V(.064f, .452f, .029f),
            new V(.063f, .091f, .046f),
            new V(-.139f, 1.283f, .024f),
            new V(-.188f, 1.015f, .021f),
            new V(.122f, 1.283f, .024f),
            new V(.16f, 1.015f, .021f),
            new V(-.07f, .926f, 0),
            new V(.055f, .926f, 0),
            new V(.055f, 1.431f, .118f)
        };
        Transform[] bones;
        V[] pivots;
        bool sunday;
        V previous;
        float phase, speed, blend, age, turn, previousAngle;
        bool wasSeated, second;
        float nextBlink, glance, ponyDeflection, ponyVelocity;
        SkinnedMeshRenderer skin;
        public void LookToward(V point, bool nearby, float dt)
        {
            V relative = transform.InverseTransformPoint(point);
            float desired = 0;
            if (nearby && !wasSeated && relative.z < .45f)
            {
                float angle = Atan2(-relative.x, -relative.z) * Rad2Deg;
                float look = Ease(.42f, .92f, Sin(age * 1.38f + (second ? 1.4f : 0f)));
                desired = Clamp(angle, -24, 24) * look * (1 - .68f * blend);
            }

            glance = Lerp(glance, desired, 1 - Exp(-dt * 5));
        }

        // Local facial coordinates match the authored head tilt in portrait_finish.py.
        static void FacialShapes(Mesh mesh, V[] vertices, Vector2[] tags)
        {
            bool b = mesh.name.StartsWith("PlayerB");
            V pivot = new V(-.009f, 1.406f, .009f);
            Quaternion tilt = Quaternion.AngleAxis(b ? 8 : -5, V.up) * Quaternion.AngleAxis(b ? 6 : -2, V.forward) * Quaternion.AngleAxis(b ? 2 : -1.8f, V.right);
            Quaternion inverse = Quaternion.Inverse(tilt);
            var blink = new V[vertices.Length];
            var uv = mesh.uv;
            var smile = new V[vertices.Length];
            for (int j = 0; j < vertices.Length; j++)
            {
                int region = RoundToInt(tags[j].x);
                if (region < 10 || region > 13)
                    continue;
                var p = inverse * (vertices[j] - pivot) + pivot;
                float u = (Abs(p.x + .009f) - (b ? .035f : .036f)) / (b ? .0201f : .0209f);
                if (region == 10 || region == 11)
                {
                    float line = (b ? 1.505f : 1.501f) + u * (b ? -.0003f : .0017f) + u * u * .0042f;
                    bool lash = region == 11;
                    blink[j] = tilt * new V(0, line - p.y + (lash ? .82f * uv[j].x : 0), lash ? -.0015f : .0058f);
                    smile[j] = tilt * new V(0, .0012f * (1 - Clamp01(u * u)), 0);
                }
                else if (region == 12)
                {
                    smile[j] = tilt * new V(0, .0027f * (1 - .51f * u), 0);
                    blink[j] = tilt * new V(0, -.00066f, 0);
                }
                else
                {
                    float corner = Clamp((p.x + .009f) / (b ? .022f : .0185f), -1, 1);
                    float lift = (b ? .0036f : .0032f) * corner * corner + .00048f * corner;
                    smile[j] = tilt * new V(.00105f * corner, lift, -.0004f);
                }
            }

            mesh.AddBlendShapeFrame("Blink", 100, blink, null, null);
            mesh.AddBlendShapeFrame("Smile", 100, smile, null, null);
            var grip = new V[vertices.Length];
            for(int i=0;i<vertices.Length;i++)
            {
                if(tags[i].y!=7 && tags[i].y!=8)continue;
                var q=vertices[i];
                float t=Ease(.738f,.66f,q.y);
                grip[i]=new V(-Sign(q.x)*.027f*t,.037f*t*t,0);
            }
            mesh.AddBlendShapeFrame("Grip",100,grip,null,null);
            // Bend the complete pleat rings over the lap, preserving their width
            // and keeping the back of the hem level with the seat cushion.
            var lap=new V[vertices.Length];
            for(int i=0;i<vertices.Length;i++)
            {
                if(tags[i].y!=4)continue;
                V q=vertices[i];
                float depth=q.z-.009f;
                float t=Ease(.954f,.795f,q.y);
                float hem=Ease(.842f,.6f,q.y);
                var folded=new V(q.x,.834f-.74f*depth-.042f*hem,q.y-.922f+depth*(1-hem));
                lap[i]=(folded-q)*t;
            }
            mesh.AddBlendShapeFrame("SeatedPleats",100,lap,null,null);
        }

        public void Smile(float amount) { SetSmile(amount); loop?.RefreshFace(); }
        void SetSmile(float amount)
        {
            if (skin && skin.sharedMesh.blendShapeCount > 1)
                skin.SetBlendShapeWeight(1, 100 * Clamp01(amount));
        }

        public void Blink(float amount) { SetBlink(amount); loop?.RefreshFace(); }
        void SetBlink(float amount)
        {
            if (skin && skin.sharedMesh.blendShapeCount > 0)
                skin.SetBlendShapeWeight(0, 100 * Clamp01(amount));
        }

        static float Ease(float a, float b, float x) => SmoothStep(0, 1, InverseLerp(a, b, x));
        static BoneWeight Mix(int a, int b = 0, float t = 0)
        {
            return t > .5f ? new BoneWeight
            {
                boneIndex0 = b,
                boneIndex1 = a,
                weight0 = t,
                weight1 = 1 - t
            }

            : new BoneWeight
            {
                boneIndex0 = a,
                boneIndex1 = b,
                weight0 = 1 - t,
                weight1 = t
            };
        }

        static BoneWeight Weights(V v, int tag, bool pony)
        {
            float h = v.y, x = v.x + .009f, u = Abs(x);
            bool right = x > 0;
            if (!pony && (tag == 0 || tag == 6) && h > 1.21f && h < 1.36f && v.z > .082f)
                return Mix(1, 16, Ease(.082f, .115f, v.z) * Ease(1.36f, 1.30f, h) * Ease(1.21f, 1.265f, h));
            if (tag == 1)
                return Mix(2);
            if (tag == 2)
                return h > 1.43f ? Mix(2, 3, Ease(1.57f, 1.43f, h)) : Mix(3, 16, Ease(1.43f, 1.31f, h));
            if (tag == 7)
                return Mix(11);
            if (tag == 8)
                return Mix(13);
            if (tag == 4)
            {
                float side = Ease(-.089f, .089f, x);
                float swing = Ease(.899f, .625f, h);
                return new BoneWeight
                {
                    boneIndex0 = 0,
                    weight0 = 1 - swing,
                    boneIndex1 = 14,
                    weight1 = swing * (1 - side),
                    boneIndex2 = 15,
                    weight2 = swing * side
                };
            }

            if (h < .626f)
            {
                int leg = right ? 7 : 4;
                if (h < .21f)
                    return Mix(leg + 1, leg + 2, Ease(.163f, .082f, h));
                return Mix(leg, leg + 1, Ease(.516f, .384f, h));
            }

            if (h > 1.32f)
                return Mix(1, 2, Ease(1.34f, 1.414f, h));
            if (tag == 5)
            {
                int arm = right ? 12 : 10;
                float influence = Ease(1.302f, 1.19f, h);
                float bend = Ease(1.084f, .958f, h);
                return new BoneWeight
                {
                    boneIndex0 = 1,
                    weight0 = 1 - influence,
                    boneIndex1 = arm,
                    weight1 = influence * (1 - bend),
                    boneIndex2 = arm + 1,
                    weight2 = influence * bend
                };
            }

            return Mix(0, 1, Ease(.945f, 1.16f, h));
        }

        public static void Skin(Mesh mesh)
        {
            var vertices = mesh.vertices;
            var tags = mesh.uv2;
            var weights = new BoneWeight[vertices.Length];
            bool pony = mesh.name.StartsWith("PlayerB");
            for (int i = 0; i < vertices.Length; i++)
                weights[i] = Weights(vertices[i], RoundToInt(tags[i].y), pony);
            var bind = new Matrix4x4[rest.Length];
            for (int i = 0; i < bind.Length; i++)
                bind[i] = Matrix4x4.Translate(-rest[i]);
            mesh.bindposes = bind;
            mesh.boneWeights = weights;
            FacialShapes(mesh, vertices, tags);
        }

        VertexLoop loop;
        float sprintWeight, driveLean;
        bool running;
        public void Bind(Mesh mesh, Material mat,Mesh clip)
        {
            second = mesh.name.StartsWith("PlayerB");
            sunday = mesh.name=="PlayerA" || mesh.name=="PlayerB";
            pivots = System.Array.ConvertAll(mesh.bindposes, m => m.inverse.MultiplyPoint3x4(V.zero));
            var rest = pivots;
            bones = new Transform[names.Length];
            for (int j = 0; j < bones.Length; j++)
            {
                int p = j == 16 && !second ? 1 : parents[j];
                bones[j] = ParkLayout.Obj(names[j], rest[j] - (p < 0 ? V.zero : rest[p]), p < 0 ? transform : bones[p]);
            }

            age = second ? .83f : 0;
            nextBlink = second ? 3.94f : 1.86f;
            phase = second ? PI * .64f : 0;
            skin = gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh;
            skin.sharedMaterial = mat;
            skin.rootBone = bones[0];
            skin.bones = bones;
            skin.localBounds = new Bounds(V.zero, new V(2.2f, 2.7f, 2.5f));
            skin.quality = SkinQuality.Bone4;
            loop=ParkLayout.Obj("Mesh sprint",V.zero,transform).gameObject.AddComponent<VertexLoop>();
            loop.Setup(clip,mat);
            loop.Connect(skin,bones);
            previous = transform.position;
            previousAngle = transform.eulerAngles.y;
        }

        // Positive rotation advances the thigh, negative rotation flexes the knee.
        void Rotate(int i, float pitch, float yaw = 0, float roll = 0) => bones[i].localRotation = Quaternion.Euler(pitch, yaw, roll);
        public void Pose(float dt, bool seated, bool ridingHorse, bool flying=false)
        {
            if (bones == null || dt <= 0)
                return;
            var rest = pivots;
            V delta = transform.position - previous;
            previous = transform.position;
            delta.y = 0;
            float travel = delta.magnitude / Max(.01f, transform.lossyScale.y);
            if (wasSeated != seated || travel > Max(.42f, 7 * dt))
            {
                travel = speed = blend = sprintWeight = driveLean = 0;
                running = false;
                phase = second ? 1.5f * PI : .5f * PI;
            }

            wasSeated = seated;
            float facing = transform.eulerAngles.y;
            turn = Lerp(turn, Clamp(DeltaAngle(previousAngle, facing) / dt, -160, 160), 1 - Exp(-dt * 7));
            previousAngle = facing;
            age += dt;
            float expression = (second ? .32f : .11f) + .105f * Sin(age * 1.35f) + .54f * Clamp01(Abs(glance) / 19f);
            SetSmile(expression * (1 - .36f * blend));
            float blinkTime = age - nextBlink;
            SetBlink(Ease(-.083f, 0, blinkTime) * Ease(.124f, .018f, blinkTime));
            if (blinkTime > .126f)
                nextBlink = age + 3.48f + 1.04f * Sin(age * 9.51f);
            float oldSpeed=speed;
            speed = Lerp(speed, seated ? 0 : travel / dt, 1 - Exp(-dt * 16));
            float demand = seated ? 0 : Ease(.025f, .85f, speed);
            blend = MoveTowards(blend, demand, dt * (demand > blend ? 7f : 5.7f));
            // A short forward press at takeoff, then settle over the hips.
            float leanTarget=Clamp((speed-oldSpeed)/dt*.32f,-3f,4f);
            driveLean=Lerp(driveLean,leanTarget,1-Exp(-10*dt));
            running=!seated && speed>(running?1.85f:2.18f);
            sprintWeight=seated?0:MoveTowards(sprintWeight,running?1:0,dt/(running?.18f:.165f));
            float mix=SmoothStep(0,1,sprintWeight);
            bool stream=!seated && loop.StreamsWalk;
            if(sunday)
                loop.transform.localRotation=Quaternion.Euler(-driveLean*mix,0,turn*.029f*mix);
            // Keep the same renderer alive through idle, acceleration and braking.
            skin.enabled=mix==0 && !stream;
            phase=Repeat(phase+travel*2*PI/Lerp(Stride.Distance(speed),sunday ? 3f : 2.26f,mix),2*PI);
            // In the sprint, toe-off and recovery start earlier than in a walk.
            // Line up the crossing ankles while both surfaces are visible.
            float sprintPhase=Repeat(phase/(2*PI)-(sunday?.10f:0),1);
            if(mix>=1){loop.Display(sprintPhase,true);return;}
            if(mix<=0 && !stream)loop.Display(0,false);
            if (skin.sharedMesh.blendShapeCount > 2)
                skin.SetBlendShapeWeight(2, seated ? 42 : 0);
            if(skin.sharedMesh.blendShapeCount>3)
                skin.SetBlendShapeWeight(3,seated && !ridingHorse ? 100 : 0);
            float stride = Stride.Distance(speed);
            float cycle = phase / (2 * PI);
            float breath = Sin(age * 2.56f);
            var left = Stride.Sample(cycle, stride, -1);
            var right = Stride.Sample(cycle + .5f, stride, 1);
            if(sunday){left.ankle.x+=.009f;right.ankle.x+=.009f;}
            float step = Clamp((right.ankle.z-left.ankle.z)/(.49f*stride),-1,1);
            float shift = Sin(phase - .115f) * blend;
            float sway = .014f;
            float swing = step * blend * 4.6f;
            float idle=sunday && !seated ? 1-blend : 0;
            // Load one leg and relax the other while standing. Keep the sole
            // targets stationary when the pelvis moves with the breath.
            float balance=idle*(second?-1f:.62f);
            Rotate(0, 0, -swing+2.2f*balance, -.74f * shift+balance*1.75f);
            V hip = rest[0] + new V(-shift * sway, 0, 0);
            float wave = Cos(2 * phase - .61f);
            float y = rest[0].y + (-.031f - .02f * wave);
            var pelvis = bones[0].localRotation;
            y = Min(y, Stride.MaxHeight(hip + pelvis * (rest[4] - rest[0]), left) + hip.y);
            y = Min(y, Stride.MaxHeight(hip + pelvis * (rest[7] - rest[0]), right) + hip.y);
            hip.y = Lerp(hip.y + .0013f * breath, y, blend);
            hip.x+=balance*(.016f+.002f*breath);
            hip.y-=idle*(second?.0062f:.0045f);
            bones[0].localPosition = hip;
            Rotate(1, -1.05f - .4f * breath - .48f * wave * blend, 1.82f * swing-3.6f*balance, .98f * shift + Clamp(turn * .011f, -2, 2) * blend-2.6f*balance);
            Rotate(2, .96f + .34f * breath + .26f * wave * blend, glance - .72f * swing + 1.15f * Sin(age * 1.3f) - turn * .026f, .68f * Sin(age * 1.47f) - .2f * shift+1.84f*balance);
            ponyDeflection = SmoothDamp(ponyDeflection, turn * .133f + glance * .33f, ref ponyVelocity, .136f, 300, dt);
            Rotate(3, -4 * blend + 4 * Sin(2 * phase - .7f) * blend, ponyDeflection, 5 * blend * Sin(phase - .7f) + 1.8f * breath);
            float drape = second ? 1 : .46f;
            Rotate(16, drape * blend * (-3.2f + 3.2f * Sin(phase * 2 - 1.39f)), drape * ponyDeflection * .58f, drape * (5 * blend * Sin(phase - 1.39f) + .87f * breath));
            for (int side = 0; side < 2; side++)
            {
                int leg = 4 + side * 3, arm = 10 + side * 2;
                float sign = side == 0 ? -1 : 1;
                float p = phase + side * PI;
                float lead = side==0?step:-step;
                float trail = .82f*lead+.18f*Cos(p-.46f);
                var foot=side==0?left:right;
                if(idle>0)
                {
                    var atRest=rest[leg+2];
                    atRest.z-=sign*(second?.023f:-.008f);
                    foot.ankle=V.Lerp(foot.ankle,atRest,idle);
                    foot.roll*=blend;
                }
                Stride.Solve(bones,rest,leg,foot,blend+idle);
                if(idle>0)bones[leg+2].localRotation*=Quaternion.Euler(0,idle*(second?6-sign*1.1f:-sign*1.1f),0);
                Rotate(arm,Lerp(-4,-6-14*lead,blend)+sign*balance,sign*blend*3,sign*(1.35f+blend*1.12f-idle*.81f));
                Rotate(arm+1,Lerp(5,11-3.7f*trail,blend));
                float fabric=(9*Cos(p-.22f)+2.1f*Sin(2*p-.46f))*blend;
                if(sunday)
                {
                    V direction = bones[leg].localRotation * V.down;
                    fabric = .81f * Atan2(-direction.z, -direction.y)*Rad2Deg + blend*1.6f*Sin(2*p-.46f);
                }
                Rotate(14+side,fabric,0,sign*blend*1.15f);
                if (seated)
                {
                    Rotate(leg, ridingHorse ? 45 : flying ? 90 : 76, 0, sign * (ridingHorse ? 37 : 5));
                    Rotate(leg + 1, ridingHorse ? -57 : flying ? -82 : -87);
                    Rotate(leg + 2, ridingHorse ? 9 : flying ? -8 : 11);
                    Rotate(14 + side, ridingHorse ? 32 : 0, 0, ridingHorse ? sign * 19 : 0);
                    Rotate(arm, ridingHorse ? 35 : flying ? 14 : 36);
                    Rotate(arm + 1, ridingHorse ? 18 : flying ? 51 : 48);
                }
            }
            if(mix>0 || stream)loop.Display(sprintPhase,true,skin,mix);
        }
    }
}
